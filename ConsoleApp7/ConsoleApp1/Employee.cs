
using System;

class Employee
{
	private string firstName;
	private string lastName;
	private double monthlySalary;

	public Employee(string firstName, string lastName,
					double monthlySalary)
	{
		this.firstName = firstName;
		this.lastName = lastName;

		if (monthlySalary > 0)
		{
			this.monthlySalary = monthlySalary;
		}
		else
		{
			this.monthlySalary = 0.0;
		}
	}

	public void SetFirstName(string firstName)
	{
		this.firstName = firstName;
	}

	public void SetLastName(string lastName)
	{
		this.lastName = lastName;
	}

	public void SetMonthlySalary(double monthlySalary)
	{
		if (monthlySalary > 0)
		{
			this.monthlySalary = monthlySalary;
		}
		else
		{
			this.monthlySalary = 0.0;
		}
	}

	// Getter methods

	public string GetFirstName()
	{
		return firstName;
	}

	public string GetLastName()
	{
		return lastName;
	}

	public double GetMonthlySalary()
	{
		return monthlySalary;
	}

	// Calculate yearly salary
	public double GetYearlySalary()
	{
		return monthlySalary * 12;
	}

	// Give 10% raise
	public void GiveRaise()
	{
		monthlySalary = monthlySalary +
						(monthlySalary * 0.10);
	}
}

class EmployeeTest
{
	static void Main()
	{
		Employee e1 = new Employee("Saqib", "Khan", 30000);

		Employee e2 = new Employee("Rahul", "Sharma", 40000);

		Console.WriteLine("Original Yearly Salaries");

		Console.WriteLine(e1.GetFirstName() + " " +
						  e1.GetLastName() + ": " +
						  e1.GetYearlySalary());

		Console.WriteLine(e2.GetFirstName() + " " +
						  e2.GetLastName() + ": " +
						  e2.GetYearlySalary());

		e1.GiveRaise();
		e2.GiveRaise();

		Console.WriteLine("\nAfter 10% Raise");

		Console.WriteLine(e1.GetFirstName() + " " +
						  e1.GetLastName() + ": " +
						  e1.GetYearlySalary());

		Console.WriteLine(e2.GetFirstName() + " " +
						  e2.GetLastName() + ": " +
						  e2.GetYearlySalary());
	}
}
