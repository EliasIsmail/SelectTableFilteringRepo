using SelectTableFilteringRepo.Models.Tabs;
using static System.Net.Mime.MediaTypeNames;
namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class SubFoo2Columns
    {
        public static IReadOnlyList<FooColumnDefinition<Foo>> Get(FooColumnContext ctx)
            => new List<FooColumnDefinition<Foo>>
            {
                BaseColumns.Name(),
                BaseColumns.Value(),

                SubProperty2()
            };

        private static FooColumnDefinition<Foo> SubProperty2() => 
        new()
        {
            Key = "SubProperty2",
            Header = "Sub Property 2",
            HeaderTextTooltip = "Sub Property 2 Column",
            SortValue = o => (o as SubFoo2)?.SubProperty2,
            CellTemplate = (o, ctx) => builder =>
            {
                if (o is SubFoo2 subFoo2)
                    builder.AddContent(0, subFoo2.SubProperty2);
            }
        };
    }
}
