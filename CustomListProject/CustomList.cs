namespace CustomListProject
{
    public class CustomList<T>
    {
        private T[] _items;
        private int _count;
        private int _capacity;

        public int Count => _count;
        public int Capacity => _capacity;

        public CustomList(int capacity = 4)
        {
            _capacity = capacity;
            _items = new T[_capacity];
            _count = 0;
        }

        private void EnsureCapacity(int min)
        {
            if (min > _capacity)
            {
                _capacity = _capacity * 2 < min ? min : _capacity * 2;
                T[] newItems = new T[_capacity];
                Array.Copy(_items, newItems, _count);
                _items = newItems;
            }
        }

        public void Add(T item)
        {
            EnsureCapacity(_count + 1);
            _items[_count++] = item;
        }

        public void AddRange(IEnumerable<T> collection)
        {
            foreach (var item in collection)
                Add(item);
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count) throw new ArgumentOutOfRangeException();
            EnsureCapacity(_count + 1);
            Array.Copy(_items, index, _items, index + 1, _count - index);
            _items[index] = item;
            _count++;
        }

        public void InsertRange(int index, IEnumerable<T> collection)
        {
            if (index < 0 || index > _count) throw new ArgumentOutOfRangeException();
            var itemsToInsert = new List<T>(collection);
            int insertCount = itemsToInsert.Count;
            EnsureCapacity(_count + insertCount);
            Array.Copy(_items, index, _items, index + insertCount, _count - index);
            for (int i = 0; i < insertCount; i++)
                _items[index + i] = itemsToInsert[i];
            _count += insertCount;
        }

        public bool Remove(T item)
        {
            int index = Array.IndexOf(_items, item, 0, _count);
            if (index < 0) return false;
            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException();
            _count--;
            if (index < _count)
                Array.Copy(_items, index + 1, _items, index, _count - index);
            _items[_count] = default!;

        }

        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException();
                _items[index] = value;
            }
        }
    }
}
