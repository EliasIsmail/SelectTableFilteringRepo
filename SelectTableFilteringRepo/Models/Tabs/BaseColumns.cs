namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class BaseColumns
    {
        public static FooColumnDefinition<Foo> Name()
            => new()
            {
                Key = "name",
                Header = "Name",
                HeaderTextTooltip = "Name Column",
                SortValue = o => o.Name,
                FilterTemplate = ColumnFilters.LimitedMulti(
                    columnCacheKey: "Name",
                    valueSelector: o => o.Name,
                    labelSelector: o => o.Name,
                    rowProviderSelector: ctx => ctx.FilterRows)
            };

        public static FooColumnDefinition<Foo> Value()
        => new()
        {
            Key = "id",
            Header = "Id",
            HeaderTextTooltip = "Value Column",
            SortValue = o => o.Value,
            FilterTemplate = ColumnFilters.LimitedMulti(
                columnCacheKey: "Value",
                valueSelector: o => o.Value,
                labelSelector: o => o.Value,
                rowProviderSelector: ctx => ctx.FilterRows)
        };
    }
}