namespace lab_4.Events;

public class TariffChangedEventArgs(string userId, double newLimit) : EventArgs
{
    public string UserId { get; } = userId;
    public double NewLimit { get; } = newLimit;
}
