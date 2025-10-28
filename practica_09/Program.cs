using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            double precio, litros, total, pago, cambio;
            Console.WriteLine("bienvenido a la gasolinera los papus");
            Console.WriteLine("MENU \n" + "1-MAGNA $19.20 \n"+ "2-DIESEL $25.30 \n" + "3-PREMIUN $22.30 \n");
            Console.WriteLine("seleccione su opcion");
            opcion = int.Parse(Console.ReadLine());
            if (opcion == 1)
            {
                Console.WriteLine("MAGNA $19.20");
                double precio1 = 19.20;
                Console.WriteLine("ingrese la cantidad de litros que desea");
                litros = double.Parse(Console.ReadLine());

                total = precio1 * litros;

                Console.WriteLine("el total es: " + total);
                Console.WriteLine("ingrese su pago en efectivo");
                pago = double.Parse(Console.ReadLine());

                cambio = pago - total;

                Console.WriteLine("su total de compra fue: " + total);
                Console.WriteLine("su cambio es de: " + cambio);

            }if (opcion == 2)
            {
                Console.WriteLine("DIESEL $25.30");
                double precio2 = 25.30;
                Console.WriteLine("ingrese la cantidad de litros que desea");
                litros = double.Parse(Console.ReadLine());

                total = precio2 * litros;

                Console.WriteLine("el total es: " + total);
                Console.WriteLine("ingrese su pago en efectivo");
                pago = double.Parse(Console.ReadLine());

                cambio = pago - total;

                Console.WriteLine("su total de compra fue:" + total);
                Console.WriteLine("su cambio es de: " + cambio);
            } if (opcion == 3)
            {
                Console.WriteLine("PREMIUN $22.30");
                double precio3 = 22.30;
                Console.WriteLine("ingrese la cantidad de litros que desea");
                litros = double.Parse(Console.ReadLine());

                total = precio3 * litros;

                Console.WriteLine("el total es: " + total);
                Console.WriteLine("ingrese su pago en efectivo");
                pago = double.Parse(Console.ReadLine());

                cambio = pago - total;

                Console.WriteLine("su total de compra fue:" + total);
                Console.WriteLine("su cambio es de: " + cambio);
            }
        }
    }
}
