using Microsoft.Data.Sqlite;
using FixFlowERP.Models;
namespace FixFlowERP.Data;

public class CustomerRepository
{
    public void Add(Customer customer)
    {
        using var connection = Database.GetConnection();

        connection.Open();

        string sql = """
            INSERT INTO Customers (Name, Phone)
            VALUES ($name, $phone);
            """;

        using var command = new SqliteCommand(sql, connection);

        command.Parameters.AddWithValue(
            "$name",
            customer.Name
        );

        command.Parameters.AddWithValue(
            "$phone",
            customer.Phone
        );

        command.ExecuteNonQuery();
    }

    public List<Customer> Read()
    {
        List<Customer> customers = new List<Customer>();

        using var connection = Database.GetConnection();

        connection.Open();

        string sql = """
        SELECT * FROM Customers;
        """;

        using var command = new SqliteCommand(sql, connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Customer customer = new Customer(
                reader.GetString(1),
                reader.GetString(2)
            );

            customer.Id = reader.GetInt32(0);

            customers.Add(customer);
        }

        return customers;
    }
}