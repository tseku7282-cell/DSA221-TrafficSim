namespace TrafficSim;

public enum LightPhase
{
    Green,
    Yellow,
    Red
}

public class TrafficLight
{
    public LightPhase Phase { get; private set; }
    public int ActiveDirection { get; private set; }
    public int GreenDuration { get; private set; }
    public int YellowDuration { get; private set; }
    public int RemainingTime { get; private set; }

    public TrafficLight(int greenDuration = 5, int yellowDuration = 2, int startDirection = 0)
    {
        SetDurations(greenDuration, yellowDuration);
        ActiveDirection = startDirection;
        Phase = LightPhase.Green;
        RemainingTime = GreenDuration;
    }

    public void SetDurations(int greenDuration, int yellowDuration)
    {
        if (greenDuration <= 0 || yellowDuration <= 0)
        {
            throw new ArgumentException("Гэрлийн хугацаа 0-ээс их байна.");
        }
        GreenDuration = greenDuration;
        YellowDuration = yellowDuration;
    }

    public void Step(Graph graph)
    {
        if (Phase == LightPhase.Green && graph.IsBlocked(ActiveDirection))
        {
            Phase = LightPhase.Yellow;
            RemainingTime = YellowDuration;
        }

        RemainingTime--;
        if (RemainingTime > 0)
        {
            return;
        }

        if (Phase == LightPhase.Green)
        {
            Phase = LightPhase.Yellow;
            RemainingTime = YellowDuration;
        }
        else if (Phase == LightPhase.Yellow)
        {
            int nextDir = graph.GetNextOpenDirection(ActiveDirection);
            if (nextDir == -1)
            {
                Phase = LightPhase.Red;
                RemainingTime = 1;
            }
            else
            {
                ActiveDirection = nextDir;
                Phase = LightPhase.Green;
                RemainingTime = GreenDuration;
            }
        }
        else // Red (бүх чиглэл хаалттай байсан үе)
        {
            int nextDir = graph.GetNextOpenDirection(ActiveDirection);
            if (nextDir != -1)
            {
                ActiveDirection = nextDir;
                Phase = LightPhase.Green;
                RemainingTime = GreenDuration;
            }
            else
            {
                RemainingTime = 1;
            }
        }
    }
}