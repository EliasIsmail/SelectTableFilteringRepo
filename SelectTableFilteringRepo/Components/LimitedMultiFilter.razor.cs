using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Diagnostics;

namespace BootstrapBlazor.Components;

public partial class LimitedMultiFilter : IAsyncDisposable
{
    [Parameter] public string? SearchPlaceHolderText { get; set; }
    [Parameter] public string? SelectAllText { get; set; }
    [Parameter] public bool ShowSearch { get; set; } = true;
    [Inject] private ILogger<LimitedMultiFilter> Logger { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;

    /// <summary>
    /// Provider: given (searchText, take) return up to 'take' items.
    /// </summary>
    [Parameter] public Func<string?, int, Task<List<SelectedItem>>>? OnGetItemsAsync { get; set; }

    /// <summary>
    /// Call the provider each time the popover is opened.
    /// </summary>
    [Parameter] public bool AlwaysTriggerGetItems { get; set; } = false;

    /// <summary>
    /// Max number of items to show (default 1000).
    /// </summary>
    [Parameter] public int MaxItems { get; set; } = 1000;

    [Parameter] public RenderFragment? LoadingTemplate { get; set; }

    [Parameter] public StringComparison StringComparison { get; set; } = StringComparison.OrdinalIgnoreCase;

    [Parameter] public int DataVersion { get; set; }
    private int _lastDataVersion = -1;

    [Parameter] public bool RenderBadges { get; set; } = false;

    private string? _searchText;
    private List<SelectedItem>? _items;
    private bool _loading;
    private readonly HashSet<string> _staged = new();

    private bool _needsRefresh = true;
    private IJSObjectReference? _module;
    private DotNetObjectReference<LimitedMultiFilter>? _dotNetRef;

    private bool _disposed;

    private CheckboxState _selectAllState = CheckboxState.UnChecked;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || _disposed) return;

        _dotNetRef = DotNetObjectReference.Create(this);
        _module = await JS.InvokeAsync<IJSObjectReference>("import", "/js/LimitedMultiFilter.js");
        await _module.InvokeVoidAsync("init", new
        {
            id = Id,
            callback = nameof(TriggerOpenCallback),
            alwaysTrigger = AlwaysTriggerGetItems,
            invoker = _dotNetRef
        });
    }


    public async ValueTask DisposeAsync()
    {
        _disposed = true;

        if (_module is not null)
        {
            try { await _module.InvokeVoidAsync("dispose", Id); } catch { /* ignore */ }
            try { await _module.DisposeAsync(); } catch { /* ignore */ }
        }

        _dotNetRef?.Dispose();
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (OnGetItemsAsync is null)
            throw new InvalidOperationException($"{GetType().Name} requires '{nameof(OnGetItemsAsync)}'.");

        SearchPlaceHolderText ??= Localizer["MultiFilterSearchPlaceHolderText"];
        SelectAllText ??= Localizer["MultiFilterSelectAllText"];

        // Version bump handling:
        if (_lastDataVersion != DataVersion)
        {
            _lastDataVersion = DataVersion;
            _needsRefresh = true;
        }
    }

    protected override async Task InvokeInitAsync()
    {
        if (OnGetItemsAsync != null)
        {
            await InvokeVoidAsync("init", Id, new
            {
                Invoker = Interop,
                Callback = nameof(TriggerOpenCallback)
            });
        }
    }

    [JSInvokable]
    public async Task TriggerOpenCallback()
    {
        Logger.LogDebug($"Opened filter modal...");
        if (_needsRefresh || AlwaysTriggerGetItems)
        {
            await RefreshAsync(fromOpen: true);
            _needsRefresh = false;
        }
    }

    private CancellationTokenSource? _searchCts;
    private async Task OnSearchValueChanged(string? val)
    {
        _searchText = val;

        // debounce ~200ms to avoid spamming provider
        _searchCts?.Cancel();
        var cts = _searchCts = new CancellationTokenSource();
        try
        {
            await Task.Delay(200, cts.Token);
            await RefreshAsync(fromOpen: false);
            _needsRefresh = false;
        }
        catch (TaskCanceledException) { /* ignore */ }
    }

    private async Task RefreshAsync(bool fromOpen)
    {
        if (OnGetItemsAsync is null) return;

        _loading = true;
        StateHasChanged();

        var fetched = await OnGetItemsAsync(_searchText, MaxItems) ?? new List<SelectedItem>();

        // reflect staged selection into UI flags
        foreach (var it in fetched)
            it.Active = _staged.Contains(it.Value);

        _items = fetched;
        _loading = false;
        StateHasChanged();
    }


    private CheckboxState GetState()
    {
        var items = _items ?? [];
        if (items.Count == 0) return CheckboxState.UnChecked;

        int selected = items.Count(i => _staged.Contains(i.Value));
        if (selected == 0) return CheckboxState.UnChecked;
        if (selected == items.Count) return CheckboxState.Checked;
        return CheckboxState.Indeterminate;
    }


    private bool GetAllState()
    {
        _selectAllState = GetState();
        return _selectAllState == CheckboxState.Checked;
    }

    private Task OnStateChanged(CheckboxState state, bool _)
    {
        if (_items is null) return Task.CompletedTask;

        bool selectAll = state == CheckboxState.Checked;

        if (selectAll)
        {
            foreach (var item in _items)
            {
                _staged.Add(item.Value);
                item.Active = true;
            }
        }
        else if (state == CheckboxState.UnChecked)
        {
            foreach (var item in _items)
            {
                _staged.Remove(item.Value);
                item.Active = false;
            }
        }
        // Indeterminate click usually toggles to checked by the Checkbox itself.
        StateHasChanged();
        return Task.CompletedTask;
    }


    public override void Reset()
    {
        _searchText = null;
        _staged.Clear();
        _items = null;                // force rebuild
        StateHasChanged();
        _ = InvokeAsync(() => RefreshAsync(fromOpen: false)); // immediate repopulate if still open
    }

    private bool IsStaged(string v) => _staged.Contains(v);
    private void SetStaged(string v, bool selected)
    {
        if (selected) _staged.Add(v); else _staged.Remove(v);
    }

    // Only build conditions from _staged (not item.Active)
    public override FilterKeyValueAction GetFilterConditions()
    {
        var filter = new FilterKeyValueAction { FilterLogic = FilterLogic.Or };
        foreach (var val in _staged)
            filter.Filters.Add(new FilterKeyValueAction { FieldKey = FieldKey, FieldValue = val, FilterAction = FilterAction.Equal });
        return filter;
    }

    public override async Task SetFilterConditionsAsync(FilterKeyValueAction filter)
    {
        // Called when a filter is already applied and the menu opens again
        _staged.Clear();
        foreach (var f in filter.Filters)
            if (f.FieldValue is { } v) _staged.Add(v.ToString()!);

        // ensure UI matches staged selections
        if (_items is null) await RefreshAsync(fromOpen: false);
        foreach (var it in _items!)
            it.Active = _staged.Contains(it.Value);

        await base.SetFilterConditionsAsync(filter);
    }


    private async Task OnClearSearchAsync()
    {
        // Cancel any pending debounce
        _searchCts?.Cancel();

        // Clear text + show full (capped) list again
        _searchText = null;

        // Immediate refresh so the UI reflects the cleared state right away
        await RefreshAsync(fromOpen: false);
    }

}
