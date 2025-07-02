namespace SpacePractice.Cargo;

public class CargoStack<T>
{   
    private int _capacity;
    private int count;
    private T[] stack;

    public CargoStack(int capacity)
    {
        _capacity = capacity;
        stack = new T[capacity];
    }

    public void Push(T item)
    {
        if (count >= _capacity)
        {
            throw new InvalidOperationException("Stack is full.");
        }
        
        stack[count] = item;
        count += 1;
    }

    public T Pop()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        
        var item = stack[--count];
        stack[count] = default(T);
        count -= 1;
        
        return item;
    }

    public T Peek()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        
        return stack[count - 1];
    }

    public void ListAllItems()
    {
        foreach (var item in stack)
        {
            if (item != null)
            {
                Console.Write(item + ", ");
            }
        }
        Console.WriteLine();
    }
}