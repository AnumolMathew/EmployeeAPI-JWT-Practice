using System;

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Department { get; set; }

    public decimal Salary { get; set; }

    public DateTime CreatedDate { get; set; }
}
