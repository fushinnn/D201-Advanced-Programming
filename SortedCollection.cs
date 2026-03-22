namespace Payments
{
    public class SortedCollection<T> where T : IComparable<T>
    {
        private List<T> items = new List<T>();

        public void AddItem(T item)
        {
            items.Add(item);
            items.Sort();
        }

        public void PrintAll()
        {
            foreach (var item in items)
            {
                System.Console.WriteLine(item);
            }
        }

    }

}