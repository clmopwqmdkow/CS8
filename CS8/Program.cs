using System;
namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sesión 25: Introducción a la recursividad 26/11/2026
            //Inicialización
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");
            //Recursividad:Cualidad de recursivo
            //Recursivo:[Algo] que se contiene a si mismo un numero definido de veces
            //Función recursiva: Función que se contiene si misma.
            //Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificador_funcion(parametros)
            {
                caso base
                caso recursivo
            }
            */
            //Ejemplo 1: Función recursiva
            int Factorial(int n)
            {
                if (n == 0)//Caso base
                {
                    return 1;
                }
                else//Caso rescursivo
                {
                    return n * Factorial(n - 1);
                }
            }
            Console.WriteLine($"Factorial:{Factorial(5)}");
            /*
            Invocacioones.  Devoluciones.  Evaluaciones
            Factorial(5).   5*Factorial(4) 4*24=120
            Factorial(4).   4*Factorial(3) 4*6=24
            Factorial(3).   3*Factorial(2) 3*2=6
            Factorial(2).   2*Factorial(1) 2*1=2
            Factorial(1).   1*Factorial(0) 1*1=1
            Factorial(0).   1              1


            */

            // Sesión 27: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            //Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");

        }
    }
}
