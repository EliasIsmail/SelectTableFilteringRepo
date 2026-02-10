namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class FooColumnRegistry
    {
        public static IReadOnlyList<FooColumnDefinition<Foo>> GetColumns(FooColumnContext ctx)
        {
            return GetSubFooColumns(ctx);
        }

        private static IReadOnlyList<FooColumnDefinition<Foo>> GetSubFooColumns(FooColumnContext ctx)
            => ctx.ObjectType switch
            {
                Type t when t == typeof(SubFoo1)
                    => SubFoo1Columns.Get(ctx),

                Type t when t == typeof(SubFoo2)
                    => SubFoo2Columns.Get(ctx),

                _ => Array.Empty<FooColumnDefinition<Foo>>()
            };
    }
}
