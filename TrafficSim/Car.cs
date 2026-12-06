namespace TrafficSim;

public class Car
{
    public int Id { get; }
    public int ArrivalStep { get; }
    public int Direction { get; }

    public Car(int id, int arrivalStep, int direction)
    {
        Id = id;
        ArrivalStep = arrivalStep;
        Direction = direction;
    }

    public int GetWaitTime(int currentStep)
    {
        return Math.Max(0, currentStep - ArrivalStep);
    }
}