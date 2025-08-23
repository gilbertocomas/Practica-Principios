using Practica_Principios;
using Practica_Principios.SOLID;

// A continuacion caso de uso de cada ejercicio
static void EjercicioUno()
{
    Console.WriteLine("Ingrese los precios de los platos (separados por comas): ");
    decimal[] prices = Console.ReadLine().Split().Select(decimal.Parse).ToArray();
    Console.Write("Desea agregar una propina personalizada? (s/n): ");
    string input = Console.ReadLine();

    decimal porcentaje = 10m;

    if (input.ToLower() == "s")
    {
        Console.WriteLine("Ingrese el porcentaje de la propina (%)");
        porcentaje = decimal.Parse(input);
    }

    var restaurant = new RestaurantBill();
    var total = restaurant.CalculateTotal(prices, porcentaje);
        
    Console.WriteLine($"Total a pagar (con propina del {porcentaje}%): " + total);
}
static void EjercicioDos()
{
    var empleado = new Payroll();
    
    Console.WriteLine("Seleccione el tipo de empleado: (1: Tiempo Completo, 2: Medio Tiempo) ");
    int tipoEmpleado = int.Parse(Console.ReadLine());
    
    Console.WriteLine("Ingrese el salario base: ");
    decimal salario = decimal.Parse(Console.ReadLine());

    decimal salarioNeto;
    
    if (tipoEmpleado == 1)
    {
        salarioNeto = empleado.CalculateSalaryForFullTime(salario);
    }
    else
    {
        decimal precioHora;
        int cantidadHoras;
        
        Console.WriteLine("Ingrese el precio de la hora: ");
        precioHora = decimal.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad de horas trabajadas: ");
        cantidadHoras = int.Parse(Console.ReadLine());
        
        salarioNeto = empleado.CalculateSalaryForPartTime(precioHora, cantidadHoras);
    }
    
    Console.WriteLine($"Salario neto despues de impuestos y bono: {salarioNeto}");
}
static void EjercicioTres()
{
    Console.WriteLine("Ingrese una opcion: 1) Agregar producto y 2) Eliminar producto");
    var input = Console.ReadLine();

    var productos = new ProductService();
    if (input.ToLower() == "1")
    {
        productos.AddProduct("Laptop", 750m);
    }
    else
    {
        productos.DeleteProduct(1);
    }
}
static void EjercicioCuatro()
{
    Console.WriteLine("Seleccione tipo de notificacion: 1) Email 2) SMS ");
    var input = Console.ReadLine();

    var notificacion = new NotificationService();
    var log = new LogNotification();
    
    Console.WriteLine("Ingrese el mensaje que desea enviar.");
    var mensaje = Console.ReadLine();
    
    if (input == "1")
    {
        Console.WriteLine("Ingrese su email: ");
        var email = Console.ReadLine();
        
        notificacion.SendEmail(mensaje, email);
    }
    else
    {
        Console.WriteLine("Ingrese su numero de telefono: ");
        var numero = Console.ReadLine();
        notificacion.SendSms(mensaje, numero);
    }
    
    log.Log(mensaje);
}