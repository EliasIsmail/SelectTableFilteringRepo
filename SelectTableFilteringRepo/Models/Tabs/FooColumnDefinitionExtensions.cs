namespace SelectTableFilteringRepo.Models.Tabs
{
    public static class FooColumnDefinitionExtensions
    {
        public static FooColumnDefinition<T> OnlyIf<T>(
            this FooColumnDefinition<T> column,
            Func<FooColumnContext, bool> predicate)
        {
            return column with
            {
                IsVisible = predicate
            };
        }

        public static FooColumnDefinition<T> OnlyInMainTable<T>(
            this FooColumnDefinition<T> column)
        {
            return column with
            {
                ShowInSelectTable = false,
                ShowInMainTable = true
            };
        }

        public static FooColumnDefinition<T> OnlyInSelectTable<T>(
            this FooColumnDefinition<T> column)
        {
            return column with
            {
                ShowInSelectTable = true,
                ShowInMainTable = false
            };
        }
    }

}
