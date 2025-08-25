using System;

namespace T001__Actividad_Semana_1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)

            {
                Console.WriteLine("Ejercicio 1 – Mayor o menor:");
                Console.WriteLine("Ejercicio 2 - Tabla de multipicar");
                Console.WriteLine("Ejercicio 3 - Contador de pares");
                int opc = Convert.ToInt32(Console.ReadLine());
                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Dame  el primer numero:");
                        int n1 = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Dame  el segundo numero:");
                        int n2 = Convert.ToInt32(Console.ReadLine());

                        if (n1 > n2)
                        {
                            Console.WriteLine("El primero es mayor");
                        }

                        else if (n1 < n2)
                        {
                            Console.WriteLine("El segundo es mayor ");

                        }

                        else
                        {
                            Console.WriteLine("Son iguales");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Tabla de multiplicar de:");
                        int tabla = Convert.ToInt32(Console.ReadLine());
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine($"{i} * {tabla}={i * tabla}");
                        }
                        break;
                    case 3:
                        int numer = 1;
                        int suma = 0;
                        while (numer <= 20)
                        {
                            if (numer % 2 == 0)
                            {
                                Console.WriteLine(numer);
                                suma += numer;
                            }
                            numer++;

                        }
                        Console.WriteLine($" la suma es:{suma}");
                        break;
                }
            }
        }
    }
}
