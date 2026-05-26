using System;
namespace NotasExamen
{
    class Program
    {
        static void Main(string[]args)
        {
            System.Console.WriteLine("Por favor ingrese la cantidad de notas");
            int cantidad = int.Parse(Console.ReadLine());

            for (int i=1;i<=cantidad;i++)
            {
                double notas;

                do
                {
                    Console.WriteLine($"Ingrese la nota {i}");
                    notas=double.Parse(Console.ReadLine());

                    if (notas<0||notas>20)
                    {
                        System.Console.WriteLine("Nota inválida, por favor ingrese una nota entre 0 y 20");
                    }
                }
                while (notas<0||notas>20);
                System.Console.WriteLine("Nota verificada y registada correctamente");
            }
        }
    }
}