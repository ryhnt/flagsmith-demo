namespace OrderService.Domain.Customers;

// Müşteri. Plan ("standard" / "pro") Flagsmith'e trait olarak gönderilir; pro-plan segmenti buna bakar.
public sealed class Customer
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Plan { get; private set; }

    public Customer(string id, string name, string plan)
    {
        Id = id;
        Name = name;
        Plan = plan;
    }
}
