namespace lab_4.Events;

public class DataUsedEventArgs(string userId, double amountUsed, double currentTraffic, double trafficLimit, bool wasAlreadyExceeded) : EventArgs
{
    public string UserId { get; } = userId;
    public double AmountUsed { get; } = amountUsed;
    public double CurrentTraffic { get; } = currentTraffic;
    public double TrafficLimit { get; } = trafficLimit;
    public bool WasAlreadyExceeded { get; } = wasAlreadyExceeded;
}
