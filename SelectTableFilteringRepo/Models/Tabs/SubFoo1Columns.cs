using SelectTableFilteringRepo.Models.Tabs;
using static System.Net.Mime.MediaTypeNames;
namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class SubFoo1Columns
    {
        public static IReadOnlyList<FooColumnDefinition<Foo>> Get(FooColumnContext ctx)
            => new List<FooColumnDefinition<Foo>>
            {
                BaseColumns.Name(),
                BaseColumns.Value(),

                SubProperty1()
            };

        private static FooColumnDefinition<Foo> SubProperty1() => 
        new()
        {
            Key = "SubProperty1",
            Header = "Sub Property 1",
            HeaderTextTooltip = "Sub Property 1 Column",
            SortValue = o => (o as SubFoo1)?.SubProperty1,
            CellTemplate = (o, ctx) => builder =>
            {
                if (o is SubFoo1 subFoo1)
                    builder.AddContent(0, subFoo1.SubProperty1);
            }
        };
    }
}
