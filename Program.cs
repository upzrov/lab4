using lab_4;
using lab_4.Events;

Console.WriteLine("Порівняння масивів (кількість збігів):\n");
int[] arrayA = [1, 5, 3, 9, 2];
int[] arrayB = [1, 4, 3, 9, 7, 10];

Console.WriteLine($"Масив A: {string.Join(", ", arrayA)}");
Console.WriteLine($"Масив B: {string.Join(", ", arrayB)}");

// Анонімний метод
ArrayComparer comparerAnon = delegate (int[] a, int[] b)
{
    int count = 0;
    int minLength = Math.Min(a.Length, b.Length);
    for (int i = 0; i < minLength; i++)
    {
        if (a[i] == b[i]) count++;
    }
    return count;
};
Console.WriteLine($"Результат нонімного методу: {comparerAnon(arrayA, arrayB)}");

// Лямбда-вираз
ArrayComparer comparerLambda = (a, b) =>
{
    int count = 0;
    int minLength = Math.Min(a.Length, b.Length);
    for (int i = 0; i < minLength; i++)
    {
        if (a[i] == b[i]) count++;
    }
    return count;
};
Console.WriteLine($"Результат лямбда-виразу: {comparerLambda(arrayA, arrayB)}\n");


var userService = new InternetServiceProvider("USER_10007", 20.0);

// Підписка на всі події
userService.TrafficExceeded += HandleTrafficExceeded;
userService.DataUsed += HandleDataUsed;
userService.TariffChanged += HandleTariffChanged;

userService.UseData(10.5);
userService.UseData(8.0);

Console.WriteLine("\nКористувач запускає 4K відео");
userService.UseData(5.0);  // подія TrafficExceeded має спрацювати тут

Console.WriteLine("\nКористувач продовжує дивитися");
userService.UseData(2.2);

PrintTrafficSummary(userService); // виклик локальної функції

userService.ChangeTariff(30.0);
userService.UseData(5.0);
PrintTrafficSummary(userService);

// Обробник використання даних
static void HandleDataUsed(object? sender, DataUsedEventArgs e)
{
    if (e.WasAlreadyExceeded)
    {
        Console.WriteLine($"{e.UserId} продовжує використовувати понад ліміт");
    }
    Console.WriteLine($"{e.UserId} використав {e.AmountUsed} GB (Всього: {e.CurrentTraffic:F2}/{e.TrafficLimit} GB)");
}

// Обробник зміни тарифу
static void HandleTariffChanged(object? sender, TariffChangedEventArgs e)
{
    Console.WriteLine($"\n{e.UserId} змінив тариф на {e.NewLimit} GB");
}

// Локальна статична функція-обробник події перевищення
static void HandleTrafficExceeded(object? sender, TrafficExceededEventArgs e)
{
    Console.WriteLine($"Перевищення трафіку {e.UserId}");

    if (sender is InternetServiceProvider service)
    {
        Console.WriteLine($"Джерело: {service.GetType().Name}");
    }

    Console.WriteLine($"Ліміт: {e.LimitGb} GB");
    Console.WriteLine($"Використано: {e.UsageGb:F2} GB");
    Console.WriteLine($"Перевищено на: {e.ExcessAmountGb:F2} GB");
}

static void PrintTrafficSummary(InternetServiceProvider service)
{
    Console.WriteLine($"Використано: {service.CurrentTrafficGb:F2}/{service.TrafficLimitGb} GB");
    if (service.CurrentTrafficGb > service.TrafficLimitGb)
    {
        Console.WriteLine($"Перевищення: {service.CurrentTrafficGb - service.TrafficLimitGb:F2} GB");
    }
}
