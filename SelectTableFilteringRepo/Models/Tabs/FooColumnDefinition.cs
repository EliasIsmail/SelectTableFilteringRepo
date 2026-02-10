using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;

namespace SelectTableFilteringRepo.Models.Tabs
{
    public record FooColumnDefinition<T>
    {
        public string Key { get; init; } = default!;
        public string Header { get; init; } = default!;
        public bool ShowHeaderTooltip { get; init; } = true;
        public string? HeaderTextTooltip { get; init; } = default!;
        public bool Filterable { get; init; } = true;

        public bool Sortable { get; init; } = true;

        public Func<T, object?>? SortValue { get; init; }
        public Func<T, FooColumnContext, RenderFragment>? CellTemplate { get; init; }
        public Func<FooColumnContext, RenderFragment?>? FilterTemplate { get; init; }

        public RenderFragment RenderFilter(FooColumnContext ctx)
            => FilterTemplate?.Invoke(ctx)
               ?? (builder => { }); // empty fragment

        public RenderFragment RenderCell(T item, FooColumnContext ctx)
            => CellTemplate?.Invoke(item, ctx)
               ?? (builder =>
               {
                   builder.AddContent(0, GetFallbackText(item, SortValue));
               });
        private static string GetFallbackText(T item, Func<T, object?>? sortValue)
        {
            if (sortValue is null)
                return string.Empty;

            var value = sortValue(item);
            return value?.ToString() ?? string.Empty;
        }


        public bool ShowInSelectTable { get; init; } = true;
        public bool ShowInMainTable { get; init; } = true;

        public Func<FooColumnContext, bool>? IsVisible { get; init; }
    }

    public record FooColumnContext(
        Type ObjectType,
        Func<IEnumerable<Foo>> FilterRows,

        int DataVersion = 0,
        Func<
            string,
            Func<Foo, object>,
            Func<Foo, string>,
            Func<IEnumerable<Foo>>,
            Func<string?, int, Task<List<SelectedItem>>>
        >? MakeLimitedGetter = null
    );
}
