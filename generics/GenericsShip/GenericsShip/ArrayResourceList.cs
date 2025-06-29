namespace GenericsShip;

public class ArrayResourceList<T>
{
    private T[] items;
    private int count;

    public ArrayResourceList(int initialCapacity = 4)
    {
        items = new T[initialCapacity];
        count = 0;
    }

    public void Add(T item)
    {
        EnsureCapacity();
        items[count++] = item;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > count)
            throw new ArgumentOutOfRangeException(nameof(index));

        EnsureCapacity();

        for (int i = count; i > index; i--)
        {
            items[i] = items[i - 1];
        }

        items[index] = item;
        count++;
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        for (int i = index; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        items[count - 1] = default!;
        count--;
    }

    public bool Contains(T item)
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(items[i], item))
                return true;
        }

        return false;
    }

    public void PrintAll()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(items[i]?.ToString());
        }
    }

    private void EnsureCapacity()
    {
        if (count >= items.Length)
        {
            int newCapacity = items.Length * 2;
            T[] newArray = new T[newCapacity];
            Array.Copy(items, newArray, items.Length);
            items = newArray;
        }
    }

    public int Count => count;
}