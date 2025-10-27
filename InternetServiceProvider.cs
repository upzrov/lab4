using lab_4.Events;

namespace lab_4;

public class InternetServiceProvider(string userId, double trafficLimitGb)
{
    public string UserId { get; private set; } = userId;
    public double TrafficLimitGb { get; private set; } = trafficLimitGb;
    public double CurrentTrafficGb { get; private set; } = 0;

    private bool isLimitExceeded = false;

    public event EventHandler<TrafficExceededEventArgs>? TrafficExceeded;
    public event EventHandler<DataUsedEventArgs>? DataUsed;
    public event EventHandler<TariffChangedEventArgs>? TariffChanged;


    public void UseData(double dataAmountGb)
    {
        bool wasExceeded = isLimitExceeded; // Стан до додавання трафіку

        CurrentTrafficGb += dataAmountGb;

        // Викликаємо подію про використання даних
        OnDataUsed(new DataUsedEventArgs(UserId, dataAmountGb, CurrentTrafficGb, TrafficLimitGb, wasExceeded));

        // Перевірка, чи ліміт перевищено вперше
        if (CurrentTrafficGb > TrafficLimitGb && !isLimitExceeded)
        {
            isLimitExceeded = true;
            var args = new TrafficExceededEventArgs(UserId, TrafficLimitGb, CurrentTrafficGb);
            OnTrafficExceeded(args); // викликає подію
        }
    }

    public void ChangeTariff(double newLimitGb)
    {
        TrafficLimitGb = newLimitGb;
        CurrentTrafficGb = 0;
        isLimitExceeded = false;

        // Викликаємо подію про зміну тарифу
        OnTariffChanged(new TariffChangedEventArgs(UserId, newLimitGb));
    }

    // Захищені методи для виклику подій
    protected virtual void OnTrafficExceeded(TrafficExceededEventArgs e)
    {
        TrafficExceeded?.Invoke(this, e);
    }

    protected virtual void OnDataUsed(DataUsedEventArgs e)
    {
        DataUsed?.Invoke(this, e);
    }

    protected virtual void OnTariffChanged(TariffChangedEventArgs e)
    {
        TariffChanged?.Invoke(this, e);
    }
}
