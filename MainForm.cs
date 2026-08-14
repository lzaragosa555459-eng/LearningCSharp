using System;
using System.Drawing;
using System.Windows.Forms;
using FixFlowERP.Data;
using FixFlowERP.Models;

namespace FixFlowERP;

public class MainForm : Form
{
    private TextBox nameTextBox;
    private TextBox phoneTextBox;
    private Button addButton;
    private DataGridView customerGrid;
    private CustomerRepository repo;
    public MainForm()
    {

        DatabaseInitializer.Initialize();

        repo = new CustomerRepository();

        // Window
        Text = "FixFlow ERP";
        Size = new Size(800, 600);
        StartPosition = FormStartPosition.CenterScreen;

        // Title
        Label title = new Label();
        title.Text = "Customer Management";
        title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        title.Location = new Point(30, 30);
        title.AutoSize = true;

        // Name label
        Label nameLabel = new Label();
        nameLabel.Text = "Name:";
        nameLabel.Location = new Point(30, 90);
        nameLabel.AutoSize = true;

        // Name textbox
        nameTextBox = new TextBox();
        nameTextBox.Location = new Point(30, 115);
        nameTextBox.Width = 300;

        // Phone label
        Label phoneLabel = new Label();
        phoneLabel.Text = "Phone:";
        phoneLabel.Location = new Point(30, 155);
        phoneLabel.AutoSize = true;

        // Phone textbox
        phoneTextBox = new TextBox();
        phoneTextBox.Location = new Point(30, 180);
        phoneTextBox.Width = 300;

        // Add button
        addButton = new Button();
        addButton.Text = "Add Customer";
        addButton.Location = new Point(30, 225);
        addButton.Width = 150;
        addButton.Height = 35;

        // Connect button to method
        addButton.Click += AddCustomer;

        // Customer table
        customerGrid = new DataGridView();
        customerGrid.Location = new Point(30, 300);
        customerGrid.Size = new Size(700, 200);

        customerGrid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        customerGrid.ColumnCount = 3;

        customerGrid.Columns[0].Name = "ID";
        customerGrid.Columns[1].Name = "Name";
        customerGrid.Columns[2].Name = "Phone";

        // Add everything to the form
        Controls.Add(title);
        Controls.Add(nameLabel);
        Controls.Add(nameTextBox);
        Controls.Add(phoneLabel);
        Controls.Add(phoneTextBox);
        Controls.Add(addButton);
        Controls.Add(customerGrid);

        LoadCustomers();
    }

    private void AddCustomer(object? sender, EventArgs e)
    {
        string name = nameTextBox.Text;
        string phone = phoneTextBox.Text;

        Customer customer = new Customer(name, phone);

        repo.Add(customer);

        LoadCustomers();

        MessageBox.Show("Customer added!");

        nameTextBox.Clear();
        phoneTextBox.Clear();
    }

    private void LoadCustomers()
    {
        customerGrid.Rows.Clear();

        List<Customer> customers = repo.Read();

        foreach (Customer customer in customers)
        {
            customerGrid.Rows.Add(
                customer.Id,
                customer.Name,
                customer.Phone
            );
        }
    }
}