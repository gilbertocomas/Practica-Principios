namespace Practica_Principios;

public class ProductService
{
    public void AddProduct(string name, decimal price)
    {
        Console.WriteLine($" Producto '{name}' agregado con exito.");
    }

    public void DeleteProduct(int productId)
    {
        Console.WriteLine($"Producto '{productId}' eliminado con exito.");
    }
}