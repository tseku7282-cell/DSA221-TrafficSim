namespace TrafficSim;

public class LinkedQueue<T>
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

    private Node? _head;
    private Node? _tail;
    private int _count;

    public int Count => _count;
    public bool IsEmpty() => _count == 0;

    public void Enqueue(T item)
    {
        Node newNode = new Node(item);
        if (_tail is null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;
            _tail = newNode;
        }
        _count++;
    }

    public T Dequeue()
    {
        if (IsEmpty() || _head is null)
        {
            throw new InvalidOperationException("Дараалал хоосон байна.");
        }

        T value = _head.Value;
        _head = _head.Next;
        _count--;

        if (_head is null)
        {
            _tail = null;
        }

        return value;
    }

    public T Peek()
    {
        if (IsEmpty() || _head is null)
        {
            throw new InvalidOperationException("Дараалал хоосон байна.");
        }

        return _head.Value;
    }
}