namespace Practica_Principios;

public class RestaurantBill
{
    public decimal CalculateTotal(decimal[] prices, decimal tipPercentage = 10m)
    {
        decimal total = prices.Sum();
        decimal tipAmount = total * (tipPercentage / 100);
        return total + tipAmount;
    }
}