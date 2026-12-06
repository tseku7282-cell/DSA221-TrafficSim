namespace TrafficSim;

public class Simulation
{
    private readonly LinkedQueue<Car>[] _queues;
    private readonly MyStack<int> _accidentStack;
    private readonly Graph _graph;
    private readonly TrafficLight _light;
    private readonly double[] _arrivalProbabilities;
    private readonly int[] _passedPerDirection;
    private readonly long[] _totalWaitStepsPerDirection;
    private readonly Random _rng;

    private int _nextCarId = 1;
    public int CurrentStep { get; private set; }
    public int Seed { get; }

    public Simulation(int seed, double[] arrivalProbabilities, int greenDuration = 5, int yellowDuration = 2)
    {
        if (arrivalProbabilities.Length != Graph.DirectionCount)
        {
            throw new ArgumentException("4 чиглэлийн магадлал шаардлагатай.");
        }

        Seed = seed;
        _rng = new Random(seed);
        _arrivalProbabilities = (double[])arrivalProbabilities.Clone();
        _queues = new LinkedQueue<Car>[Graph.DirectionCount];
        _passedPerDirection = new int[Graph.DirectionCount];
        _totalWaitStepsPerDirection = new long[Graph.DirectionCount];

        for (int i = 0; i < Graph.DirectionCount; i++)
        {
            _queues[i] = new LinkedQueue<Car>();
        }

        _accidentStack = new MyStack<int>();
        _graph = new Graph();
        _light = new TrafficLight(greenDuration, yellowDuration, 0);
    }

    public void AddManualCar(int direction)
    {
        ValidateDirection(direction);
        _queues[direction].Enqueue(new Car(_nextCarId++, CurrentStep, direction));
    }

    public void RecordAccident(int direction)
    {
        ValidateDirection(direction);
        if (!_graph.IsBlocked(direction))
        {
            _graph.SetBlocked(direction, true);
            _accidentStack.Push(direction);
        }
    }

    public bool ResolveLastAccident()
    {
        if (_accidentStack.IsEmpty())
        {
            return false;
        }

        int lastDir = _accidentStack.Pop();
        _graph.SetBlocked(lastDir, false);
        return true;
    }

    public void UpdateLightDurations(int greenDuration, int yellowDuration)
    {
        _light.SetDurations(greenDuration, yellowDuration);
    }

    public void StepOnce()
    {
        CurrentStep++;

        // 1. Чиглэл бүрд шинэ машин ирэх эсэхийг шийдэж дараалалд нэмэх
        for (int d = 0; d < Graph.DirectionCount; d++)
        {
            if (_rng.NextDouble() < _arrivalProbabilities[d])
            {
                _queues[d].Enqueue(new Car(_nextCarId++, CurrentStep, d));
            }
        }

        // 2. Гэрлэн дохионы үлдсэн хугацааг 1-ээр хасаж төлөв шилжүүлэх
        _light.Step(_graph);

        // 3. Ногоон гэрэлтэй, осолгүй чиглэлийн дарааллаас машин нэвтрүүлэх
        int activeDir = _light.ActiveDirection;
        if (_light.Phase == LightPhase.Green && !_graph.IsBlocked(activeDir) && !_queues[activeDir].IsEmpty())
        {
            Car passedCar = _queues[activeDir].Dequeue();
            _passedPerDirection[activeDir]++;
            _totalWaitStepsPerDirection[activeDir] += passedCar.GetWaitTime(CurrentStep);
        }

        // 4. Хүлээж буй болон нэвтэрсэн машины тоо, хүлээлгийн дундаж хугацааг шинэчлэх
        // (WaitingCount болон AverageWaitTime нь тухайн мөчийн төлөвөөр тооцогдоно)
    }

    public void RunSteps(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            StepOnce();
        }
    }

    public int GetWaitingCount(int direction)
    {
        ValidateDirection(direction);
        return _queues[direction].Count;
    }

    public int GetPassedCount(int direction)
    {
        ValidateDirection(direction);
        return _passedPerDirection[direction];
    }

    public int GetTotalPassed()
    {
        int sum = 0;
        for (int i = 0; i < Graph.DirectionCount; i++)
        {
            sum += _passedPerDirection[i];
        }
        return sum;
    }

    public double GetAverageWaitTime(int direction)
    {
        ValidateDirection(direction);
        if (_passedPerDirection[direction] == 0)
        {
            return 0.0;
        }
        return (double)_totalWaitStepsPerDirection[direction] / _passedPerDirection[direction];
    }

    public string GetCongestionLevel(int direction)
    {
        int waiting = GetWaitingCount(direction);
        if (waiting < 5) return "Бага";
        if (waiting < 12) return "Дунд";
        return "Их";
    }

    public string GetSummaryReport()
    {
        string[] names = { "Хойд", "Зүүн", "Урд", "Баруун" };
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Алхам: {CurrentStep} | Seed: {Seed} | Гэрэл: {names[_light.ActiveDirection]} - {_light.Phase} ({_light.RemainingTime} сек)");
        sb.AppendLine($"Нийт нэвтэрсэн: {GetTotalPassed()}");

        for (int i = 0; i < Graph.DirectionCount; i++)
        {
            string status = _graph.IsBlocked(i) ? " [ОСОЛТОЙ/ХААЛТТАЙ]" : "";
            sb.AppendLine($"  {names[i]}: Хүлээж буй={GetWaitingCount(i)}, Нэвтэрсэн={GetPassedCount(i)}, Дундаж хүлээлт={GetAverageWaitTime(i):F2}с, Түгжрэл={GetCongestionLevel(i)}{status}");
        }

        return sb.ToString();
    }

    private static void ValidateDirection(int direction)
    {
        if (direction < 0 || direction >= Graph.DirectionCount)
        {
            throw new ArgumentOutOfRangeException(nameof(direction), "Чиглэл 0..3 хооронд байна.");
        }
    }
}