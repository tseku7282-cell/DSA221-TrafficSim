namespace TrafficSim;

public class Graph
{
    public const int DirectionCount = 4;
    private readonly bool[] _blocked = new bool[DirectionCount];
    private readonly int[] _nextDirection = new int[DirectionCount];

    public Graph()
    {
        for (int i = 0; i < DirectionCount; i++)
        {
            _blocked[i] = false;
            _nextDirection[i] = (i + 1) % DirectionCount;
        }
    }

    public void SetBlocked(int direction, bool blocked)
    {
        ValidateDirection(direction);
        _blocked[direction] = blocked;
    }

    public bool IsBlocked(int direction)
    {
        ValidateDirection(direction);
        return _blocked[direction];
    }

    public int GetNextOpenDirection(int fromDirection)
    {
        ValidateDirection(fromDirection);
        int candidate = _nextDirection[fromDirection];

        for (int checkedCount = 0; checkedCount < DirectionCount; checkedCount++)
        {
            if (!_blocked[candidate])
            {
                return candidate;
            }
            candidate = _nextDirection[candidate];
        }

        return -1; // Бүх чиглэл хаалттай үед
    }

    private static void ValidateDirection(int direction)
    {
        if (direction < 0 || direction >= DirectionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(direction), "Чиглэл 0..3 хооронд байна.");
        }
    }
}