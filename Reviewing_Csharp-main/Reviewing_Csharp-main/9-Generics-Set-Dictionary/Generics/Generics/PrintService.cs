namespace Generics
{
    public class PrintService<T>
    {
        private readonly List<T> _values;
        private readonly int _capacity;

        public PrintService(int capacity = 3)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
            }

            _capacity = capacity;
            _values = new List<T>(capacity);
        }

        public void AddValue(T value)
        {
            if (_values.Count == _capacity)
            {
                throw new InvalidOperationException("Print service is full.");
            }

            _values.Add(value);
        }

        public T First()
        {
            if (_values.Count == 0)
            {
                throw new InvalidOperationException("Print service is empty.");
            }

            return _values[0];
        }

        public void Print()
        {
            Console.WriteLine($"[{string.Join(", ", _values)}]");
        }
    }
}
