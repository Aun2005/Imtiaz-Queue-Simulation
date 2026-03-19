namespace ImtiazQueueSimulation;

public class Customer
{
    private static int _idCounter = 1;

    public int Id { get; }
    public string Name { get; }
    public DateTime ArrivalTime { get; }
    public DateTime? ServiceStartTime { get; set; }
    public DateTime? ServiceEndTime { get; set; }
    public int ServiceDuration { get; } // in seconds (simulation seconds)
    public int AssignedServer { get; set; } = -1;

    public CustomerStatus Status { get; set; } = CustomerStatus.Waiting;

    private static readonly string[] Names = {
        "Aun", "Iman", "Arish", "Fatima", "Mala", "Zainab",
        "Aazmeer", "Ayesha", "Bilal", "Hira", "Kamran", "Nadia",
        "Tariq", "Sana", "Imran", "Maryam", "Faisal", "Rania",
        "Omar", "Layla", "Zubair", "Amna", "Junaid", "Mehwish"
    };

    public Customer(DateTime arrivalTime, Random rng)
    {
        Id = _idCounter++;
        Name = Names[rng.Next(Names.Length)];
        ArrivalTime = arrivalTime;
        ServiceDuration = rng.Next(4, 15); // 4–14 simulation seconds
    }

    public static void ResetCounter() => _idCounter = 1;

    public double WaitTime => ServiceStartTime.HasValue
        ? (ServiceStartTime.Value - ArrivalTime).TotalSeconds
        : 0;

    public double TotalTime => ServiceEndTime.HasValue
        ? (ServiceEndTime.Value - ArrivalTime).TotalSeconds
        : 0;
}

public enum CustomerStatus
{
    Waiting,
    BeingServed,
    Done
}