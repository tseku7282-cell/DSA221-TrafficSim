namespace TrafficSim;

public class MyStack<T>
{
    private sealed class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? _top;
    private int _count;

    public int Count => _count;
    public bool IsEmpty() => _count == 0;

    public void Push(T item)
    {
        Node node = new Node(item)
        {
            Next = _top
        };
        _top = node;
        _count++;
    }

    public T Pop()
    {
        if (IsEmpty() || _top is null)
        {
            throw new InvalidOperationException("Stack хоосон байна.");
        }

        T value = _top.Value;
        _top = _top.Next;
        _count--;
        return value;
    }

    public T Peek()
    {
        if (IsEmpty() || _top is null)
        {
            throw new InvalidOperationException("Stack хоосон байна.");
        }

        return _top.Value;
    }
}