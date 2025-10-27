namespace lab_4.Events;

public class TrafficExceededEventArgs(string userId, double limitGb, double usageGb) : EventArgs
{
    public string UserId { get; } = userId;
    public double LimitGb { get; } = limitGb;
    public double UsageGb { get; } = usageGb;
    public double ExcessAmountGb => UsageGb - LimitGb;
}
