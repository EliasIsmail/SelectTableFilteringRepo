namespace SelectTableFilteringRepo.Models
{
    public class Foo
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class SubFoo1 : Foo
    {
        public string SubProperty1 { get; set; }
    }

    public class SubFoo2 : Foo
    {
        public string SubProperty2 { get; set; }
    }
}
