using System;

namespace Proyecto_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            Console.WriteLine("Ingresa tu nombre: ");
            nombre = Console.ReadLine().ToUpper();

            Console.WriteLine($"Bienvenido {nombre}");

            Console.ReadKey();
        }
    }
}
