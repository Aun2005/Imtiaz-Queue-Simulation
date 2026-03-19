namespace ImtiazQueueSimulation;

public class QueueSimulation
{
    public List<CashierServer> Servers { get; } = new();
    public Queue<Customer> WaitingQueue { get; } = new();
    public List<Customer> AllCustomers { get; } = new();
    public List<Customer> CompletedCustomers { get; } = new();

    private readonly Random _rng = new();
    private DateTime _simTime;
    private double _nextArrivalIn; // seconds until next customer
    private bool _running;

    public int TotalArrived => AllCustomers.Count;
    public int TotalServed => CompletedCustomers.Count;
    public int QueueLength => WaitingQueue.Count;

    public double AverageWaitTime => CompletedCustomers.Count > 0
        ? CompletedCustomers.Average(c => c.WaitTime)
        : 0;

    public double AverageServiceTime => CompletedCustomers.Count > 0
        ? CompletedCustomers.Average(c => c.ServiceEndTime.HasValue && c.ServiceStartTime.HasValue
            ? (c.ServiceEndTime.Value - c.ServiceStartTime.Value).TotalSeconds : 0)
        : 0;

    public double ArrivalRateSeconds { get; set; } = 5.0; // mean seconds between arrivals

    public event Action<Customer>? CustomerArrived;
    public event Action<Customer, CashierServer>? CustomerServed;
    public event Action<Customer>? CustomerCompleted;
    public event Action? SimulationTick;

    public QueueSimulation()
    {
        for (int i = 0; i < 3; i++)
            Servers.Add(new CashierServer(i));
    }

    public void Start()
    {
        Reset();
        _running = true;
        _simTime = DateTime.Now;
        _nextArrivalIn = GetNextArrival();
    }

    public void Stop() => _running = false;

    public void Reset()
    {
        _running = false;
        WaitingQueue.Clear();
        AllCustomers.Clear();
        CompletedCustomers.Clear();
        Customer.ResetCounter();
        foreach (var s in Servers) s.Reset();
    }

    // Called every real-time tick; stepSeconds = simulated seconds per real tick
    public void Tick(double stepSeconds)
    {
        if (!_running) return;

        _nextArrivalIn -= stepSeconds;
        _simTime = _simTime.AddSeconds(stepSeconds);

        // Arrival
        while (_nextArrivalIn <= 0)
        {
            var c = new Customer(_simTime, _rng);
            AllCustomers.Add(c);
            WaitingQueue.Enqueue(c);
            CustomerArrived?.Invoke(c);
            _nextArrivalIn += GetNextArrival();
        }

        // Try to complete service
        foreach (var server in Servers)
        {
            if (server.IsBusy && server.TryComplete(_simTime))
            {
                var done = CompletedCustomers.Count > 0
                    ? CompletedCustomers[^1]
                    : null;
                // find the just-completed one
                var justDone = AllCustomers.LastOrDefault(c =>
                    c.Status == CustomerStatus.Done && !CompletedCustomers.Contains(c));
                if (justDone != null)
                {
                    CompletedCustomers.Add(justDone);
                    CustomerCompleted?.Invoke(justDone);
                }
            }
        }

        // Assign waiting customers to free servers
        foreach (var server in Servers)
        {
            if (!server.IsBusy && WaitingQueue.Count > 0)
            {
                var next = WaitingQueue.Dequeue();
                server.AssignCustomer(next, _simTime);
                CustomerServed?.Invoke(next, server);
            }
        }

        SimulationTick?.Invoke();
    }

    private double GetNextArrival()
    {
        // Exponential distribution
        return -ArrivalRateSeconds * Math.Log(1 - _rng.NextDouble());
    }
}