namespace Practica_Principios;

public class Payroll
{

    public decimal CalculateSalaryForFullTime(decimal baseSalary)
    {
        return CalculateNetSalary(baseSalary);
    }

    public decimal CalculateSalaryForPartTime(decimal hourlyRate, int hoursWorked)
    {
        decimal salary = hourlyRate * hoursWorked;
        return CalculateNetSalary(salary);  
    }

    private decimal CalculateNetSalary(decimal salary)
    {
        decimal tax = CalculateTax(salary);
        decimal bonus = CalculateBonus(salary);
        return salary + bonus - tax;
    }
    
    private decimal CalculateTax(decimal salary)
    {
        return salary * 0.18m;
    }
    
    private decimal CalculateBonus(decimal salary)
    {
        return salary * 0.05m;
    }
}