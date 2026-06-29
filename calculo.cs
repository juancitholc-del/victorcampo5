using System;
using System.Collections.Generic;
using System.Text;

namespace venta
{
    internal class calculo
    {
        public static double CalcularSubtotal(double precio, int cantidad)
        {
            return precio * cantidad;
        }

        
        public static void AplicarDescuento(ref double total)
        {
           
            if (total >= 500)
            {
                total = total - (total * 0.10);
            }
        }
    }
}
