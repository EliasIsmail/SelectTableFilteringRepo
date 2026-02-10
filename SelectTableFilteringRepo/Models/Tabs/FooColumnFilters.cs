using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;

namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class ColumnFilters
    {
        public static Func<FooColumnContext, RenderFragment> LimitedMulti(
            string columnCacheKey,
            Func<Foo, object> valueSelector,
            Func<Foo, string> labelSelector,
            Func<FooColumnContext, Func<IEnumerable<Foo>>> rowProviderSelector
        )
            => ctx => builder =>
            {
                if (ctx.MakeLimitedGetter is null)
                    return;

                var seq = 0;

                builder.OpenComponent<FilterProvider>(seq++);
                builder.AddAttribute(seq++, "ChildContent", (RenderFragment)(fpBuilder =>
                {
                    var fSeq = 0;

                    fpBuilder.OpenComponent<LimitedMultiFilter>(fSeq++);
                    fpBuilder.AddAttribute(fSeq++, "ShowSearch", true);
                    fpBuilder.AddAttribute(fSeq++, "MaxItems", 1000);
                    fpBuilder.AddAttribute(fSeq++, "DataVersion", ctx.DataVersion);
                    fpBuilder.AddAttribute(fSeq++, "SearchPlaceHolderText", "Search...");

                    fpBuilder.AddAttribute(
                        fSeq++,
                        "OnGetItemsAsync",
                        ctx.MakeLimitedGetter(
                            columnCacheKey,
                            valueSelector,
                            labelSelector,
                            rowProviderSelector(ctx)
                        )
                    );

                    fpBuilder.CloseComponent();
                }));

                builder.CloseComponent();
            };
    }
}
