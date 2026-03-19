namespace ImtiazQueueSimulation;

public class CashierServer
{
    public int Id { get; }
    public string Name { get; }
    public Customer? CurrentCustomer { get; private set; }
    public bool IsBusy => CurrentCustomer != null;
    public int CustomersServed { get; private set; }
    public double TotalServiceTime { get; private set; }
    public DateTime? BusyUntil { get; private set; }

    // Progress for UI display (0.0 to 1.0)
    public double ServiceProgress { get; private set; }

    private static readonly string[] CashierNames = { "Cashier A", "Cashier B", "Cashier C" };

    public CashierServer(int id)
    {
        Id = id;
        Name = CashierNames[id];
    }

    public void AssignCustomer(Customer customer, DateTime now)
    {
        CurrentCustomer = customer;
        customer.ServiceStartTime = now;
        customer.AssignedServer = Id;
        customer.Status = CustomerStatus.BeingServed;
        BusyUntil = now.AddSeconds(customer.ServiceDuration);
        ServiceProgress = 0.0;
    }

    public bool TryComplete(DateTime now)
    {
        if (CurrentCustomer == null || BusyUntil == null) return false;

        // Update progress
        double elapsed = (now - CurrentCustomer.ServiceStartTime!.Value).TotalSeconds;
        double total = CurrentCustomer.ServiceDuration;
        ServiceProgress = Math.Min(1.0, elapsed / total);

        if (now >= BusyUntil.Value)
        {
            CurrentCustomer.ServiceEndTime = now;
            CurrentCustomer.Status = CustomerStatus.Done;
            CustomersServed++;
            TotalServiceTime += CurrentCustomer.ServiceDuration;
            CurrentCustomer = null;
            BusyUntil = null;
            ServiceProgress = 0.0;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        CurrentCustomer = null;
        BusyUntil = null;
        ServiceProgress = 0.0;
        CustomersServed = 0;
        TotalServiceTime = 0;
    }
}