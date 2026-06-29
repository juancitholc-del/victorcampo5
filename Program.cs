
using venta;

class Program
{
    static void Main(string[] args)
    {
       
        string producto;
        double precioUnitario;
        int cantidad;
        double subtotal;
        double total;

        inicio.Cabecera();

        Console.Write("Ingrese el nombre del producto: ");
        producto = Console.ReadLine();

        Console.Write("Ingrese el precio unitario: S/ ");
        precioUnitario = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la cantidad: ");
        cantidad = Convert.ToInt32(Console.ReadLine());

        subtotal = calculo.CalcularSubtotal(precioUnitario, cantidad);
        
        total = subtotal;

        calculo.AplicarDescuento(ref total);

        boleta.MostrarCompra(producto, cantidad, precioUnitario, subtotal, total);

        Console.ReadKey();
    }
}