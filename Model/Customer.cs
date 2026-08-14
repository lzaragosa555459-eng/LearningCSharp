namespace FixFlowERP.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }

    public Customer(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }
}