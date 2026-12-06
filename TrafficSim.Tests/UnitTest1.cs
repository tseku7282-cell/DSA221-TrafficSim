using TrafficSim;
using Xunit;

namespace TrafficSim.Tests;

public class UnitTest1
{
    // --- LinkedQueue тестүүд ---

    [Fact]
    public void Queue_NewQueue_IsEmptyAndCountZero()
    {
        var q = new LinkedQueue<int>();
        Assert.True(q.IsEmpty());
        Assert.Equal(0, q.Count);
    }

    [Fact]
    public void Queue_DequeueOnEmpty_ThrowsException()
    {
        var q = new LinkedQueue<int>();
        Assert.Throws<InvalidOperationException>(() => q.Dequeue());
    }

    [Fact]
    public void Queue_PeekOnEmpty_ThrowsException()
    {
        var q = new LinkedQueue<int>();
        Assert.Throws<InvalidOperationException>(() => q.Peek());
    }

    [Fact]
    public void Queue_SingleElementEnqueueAndDequeue_BecomesEmptyAgain()
    {
        var q = new LinkedQueue<string>();
        q.Enqueue("Car-1");
        Assert.Equal(1, q.Count);

        string item = q.Dequeue();
        Assert.Equal("Car-1", item);
        Assert.True(q.IsEmpty());
        Assert.Equal(0, q.Count);
    }

    [Fact]
    public void Queue_MultipleElements_FollowsFifoAndReusesPointers()
    {
        var q = new LinkedQueue<int>();
        q.Enqueue(10);
        q.Enqueue(20);
        q.Enqueue(30);

        Assert.Equal(10, q.Dequeue());
        Assert.Equal(20, q.Peek());
        Assert.Equal(20, q.Dequeue());
        Assert.Equal(30, q.Dequeue());
        Assert.True(q.IsEmpty());

        q.Enqueue(99);
        Assert.Equal(99, q.Dequeue());
        Assert.True(q.IsEmpty());
    }

    // --- MyStack тестүүд ---

    [Fact]
    public void Stack_NewStack_IsEmptyAndCountZero()
    {
        var s = new MyStack<int>();
        Assert.True(s.IsEmpty());
        Assert.Equal(0, s.Count);
    }

    [Fact]
    public void Stack_PopOnEmpty_ThrowsException()
    {
        var s = new MyStack<int>();
        Assert.Throws<InvalidOperationException>(() => s.Pop());
    }

    [Fact]
    public void Stack_PeekOnEmpty_ThrowsException()
    {
        var s = new MyStack<int>();
        Assert.Throws<InvalidOperationException>(() => s.Peek());
    }

    [Fact]
    public void Stack_SingleElementPushAndPop_BecomesEmptyAgain()
    {
        var s = new MyStack<int>();
        s.Push(3);
        Assert.Equal(3, s.Pop());
        Assert.True(s.IsEmpty());
    }

    [Fact]
    public void Stack_MultipleAccidents_PopsInLifoOrder()
    {
        var s = new MyStack<int>();
        s.Push(0);
        s.Push(2);
        s.Push(3);

        Assert.Equal(3, s.Peek());
        Assert.Equal(3, s.Pop());
        Assert.Equal(2, s.Pop());
        Assert.Equal(0, s.Pop());
        Assert.True(s.IsEmpty());
    }

    // --- Graph тестүүд ---

    [Fact]
    public void Graph_InitialDirections_AreAllOpen()
    {
        var g = new Graph();
        for (int d = 0; d < 4; d++)
        {
            Assert.False(g.IsBlocked(d));
        }
        Assert.Equal(1, g.GetNextOpenDirection(0));
    }

    [Fact]
    public void Graph_BlockedDirection_IsSkippedWhenFindingNextOpen()
    {
        var g = new Graph();
        g.SetBlocked(1, true);
        Assert.True(g.IsBlocked(1));
        Assert.Equal(2, g.GetNextOpenDirection(0));
    }

    [Fact]
    public void Graph_UnblockDirection_BecomesAvailableAgain()
    {
        var g = new Graph();
        g.SetBlocked(1, true);
        g.SetBlocked(1, false);
        Assert.False(g.IsBlocked(1));
        Assert.Equal(1, g.GetNextOpenDirection(0));
    }

    [Fact]
    public void Graph_AllDirectionsBlocked_ReturnsMinusOne()
    {
        var g = new Graph();
        for (int d = 0; d < 4; d++)
        {
            g.SetBlocked(d, true);
        }
        Assert.Equal(-1, g.GetNextOpenDirection(0));
    }

    [Fact]
    public void Graph_InvalidDirection_ThrowsOutOfRangeException()
    {
        var g = new Graph();
        Assert.Throws<ArgumentOutOfRangeException>(() => g.SetBlocked(-1, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => g.GetNextOpenDirection(4));
    }
}