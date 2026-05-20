using System.Collections;

namespace Коллекции
{
    internal class SmartStack<T> : IEnumerable<T>, IEnumerable
    {
        private T[] items;
        private int count;
        public SmartStack()
        {
            items = new T[4];
            count = 0;
        }
        public SmartStack(int parameter)
        {
            Console.WriteLine("Введите параметр");
            parameter = int.Parse(Console.ReadLine());
            if (parameter < 0)
                throw new ArgumentException("Параметр не должен быть отрицательным.");

            items = new T[parameter];
            count = 0;
        }
        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException("Стек пуст.");

            var temp = new List<T>(collection);
            items = new T[temp.Count];
            count = temp.Count;

            for (int i = 0; i < temp.Count; i++)
            {
                items[i] = temp[temp.Count - 1 - i];
            }
        }
        public void Push(T item)
        {
            if (count == items.Length)
            {
                Array.Resize(ref items, items.Length * 2);
            }
            items[count] = item;
            count++;
        }


        public void PushRange(IEnumerable<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            var tempList = new List<T>(items);

            foreach (var item in tempList.AsEnumerable().Reverse())
            {
                Push(item);
            }
        }

        public T Pop()
        {
            if (count == 0)
                throw new InvalidOperationException("Стек пуст.");

            T result = items[count - 1];
            items[count - 1] = default(T);
            count--;
            return result;
        }

        public T Peek()
        {
            if (count == 0)
                throw new InvalidOperationException("Стек пуст.");

            return items[count - 1];
        }
        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(items[i], item))
                    return true;
            }
            return false;
        }

        public int Count => count;
        public int Capacity => items.Length;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new ArgumentOutOfRangeException(nameof(index));


                return items[count - 1 - index];
            }
            set
            {
                if (index < 0 || index >= count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                items[count - 1 - index] = value;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = count - 1; i >= 0; i--)
            {
                yield return items[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
Console.WriteLine("Hello, World!");
