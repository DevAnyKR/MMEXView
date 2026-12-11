namespace MMEXView.Externals.Data
{
    public record Table
    {
        public string Name { get; private set; }

        public Table(string name)
        {
            Name = name;
        }
    }
}
