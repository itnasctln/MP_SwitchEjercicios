using System;

namespace and_or
{
    class Program
    {
        static void Main(string[] args)
        {
            /*1. Hacer un programa que solicite el ingreso de dos números y luego calcular:
            La resta si el primero es mayor que el segundo.
            La suma si son iguales.
            El producto si el primero es menor.
            Se deberá emitir un cartel por pantalla con el resultado correspondiente.*/

            Console.WriteLine("Ingrese el primer número:");
            int numero1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo número:");
            int numero2 = Convert.ToInt32(Console.ReadLine());

            if (numero1 > numero2)
            {
                int resta = numero1 - numero2;
                Console.WriteLine($"La resta de {numero1} y {numero2} es: {resta}");
            }
            else if (numero1 == numero2)
            {
                int suma = numero1 + numero2;
                Console.WriteLine($"La suma de {numero1} y {numero2} es: {suma}");
            }
            else
            {
                int producto = numero1 * numero2;
                Console.WriteLine($"El producto de {numero1} y {numero2} es: {producto}");
            }



            /* 2. Un importante negocio de desinfectante líquido realiza descuentos dependiendo de la
            cantidad de litros vendidos según la siguiente escala:
                Si vende menos de 100 litros, no hay descuento.
                Si vende entre 101 y 300 litros, el descuento es del 10%.
                Si vende entre 301 y 500 litros, el descuento es del 15%.
                Finalmente, si la venta es de más de 500 litros, el descuento es del 25%.
            Hacer un programa que solicite el ingreso del importe total de la venta y la
            cantidad de litros vendidos y calcule y emita el importe con el descuento  aplicado..
            */

            Console.WriteLine("Ingrese la cantidad de litros vendidos:");
            int litrosVendidos = Convert.ToInt32(Console.ReadLine());

            if (litrosVendidos < 100)
            {
                Console.WriteLine("No hay descuento aplicado. usted paga el total de la venta.");
            }
            else if (litrosVendidos >= 101 && litrosVendidos <= 300)
            {
                Console.WriteLine("Descuento del 10% aplicado. usted paga" + litrosVendidos * 0.90 + " Litros.");
            }
            else if (litrosVendidos >= 301 && litrosVendidos <= 500)
            {
                Console.WriteLine("Descuento del 15% aplicado. Usted paga " + litrosVendidos * 0.85 + " Litros.");
            }
            else
            {
                Console.WriteLine("Descuento del 25% aplicado. Usted paga " + litrosVendidos * 0.75 + " Litros.");
            }




            /* ejercicio PC*/

            Console.WriteLine("Selecciona procesador: 1-sería i5, 2-sería i7, 3-sería i9");
        int procesador = int.Parse(Console.ReadLine());

        Console.WriteLine("Selecciona RAM: 1-8GB, 2-16GB, 3-32GB");
        int ram = int.Parse(Console.ReadLine());

        Console.WriteLine("¿Desea extender el disco a 1TB? (1 = Sí, 0 = No)");
        int extenderDisco = int.Parse(Console.ReadLine());

        //iniciamos el rpcio en 0
            int precio = 0;

        switch (ram)
        {
            case 1: // 8GB
                switch (procesador)
                {
                    case 1: precio = 800; break; // i5
                    case 2: precio = 900; break; // i7
                    case 3: precio = 1200; break; // i9
                }
                break;

            case 2: // 16GB
                switch (procesador)
                {
                    case 1: precio = 900; break;
                    case 2: precio = 1000; break;
                    case 3: precio = 1400; break;
                }
                break;

            case 3: // 32GB
                switch (procesador)
                {
                    case 1: precio = 1200; break;
                    case 2: precio = 1400; break;
                    case 3: precio = 2000; break;
                }
                break;

            default:
                Console.WriteLine("RAM inválida.");
                return;
        }

        if (extenderDisco == 1)
        {
            precio += 300;
        }

        Console.WriteLine($"El precio total de la máquina es: USD {precio}");



        }
    }
}
