namespace StringsSorter
{
    public enum SortCondition
    {
        Ascending = 1,
        Descending = -1,
    };

    internal class ComparableString : IComparable<ComparableString>
    {
        public string Value { get; }
        public static SortCondition CurrentSortCondition { private get; set; }

        public ComparableString(string value)
        {
            Value = value;
        }

        public int CompareTo(ComparableString? other)
        {
            if (other == null)
            {
                return (int)CurrentSortCondition;
            }
            return (int) CurrentSortCondition * Value.Length.CompareTo(other.Value.Length);
        }
    }
}
