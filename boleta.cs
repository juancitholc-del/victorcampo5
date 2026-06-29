using System;
using System.Collections.Generic;
using System.Text;

namespace venta
{
    internal class boleta
    {
       public static void MostrarCompra(string producto, int cantidad,
                                 double precio, double subtotal, double total)
        {
            Console.WriteLine("\n========= BOLETA =========");
            Console.WriteLine("Producto          : " + producto);
            Console.WriteLine("Cantidad          : " + cantidad);
            Console.WriteLine("Precio Unitario   : S/ " + precio);
            Console.WriteLine("Subtotal          : S/ " + subtotal);
            Console.WriteLine("Total a pagar     : S/ " + total);
            Console.WriteLine("==========================");

        }
    }
}
