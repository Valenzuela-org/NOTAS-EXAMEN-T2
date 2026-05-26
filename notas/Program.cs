using System;
using System.Diagnostics;
namespace NotasExamen
{
    class Program
    {
        static void Main(string[]args)
        {
            System.Console.WriteLine("Por favor ingrese la cantidad de notas");
            int cantidad = int.Parse(Console.ReadLine());

            double SumaNotas=0;
            double NotaMax=-1;
            double NotaMin=21;
            double Promedio=0;
            int aprobados=0;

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
                SumaNotas=SumaNotas+notas;
                if (notas>NotaMax)
                {
                    NotaMax=notas;
                }
                if (notas<NotaMin)
                {
                    NotaMin=notas;
                }
                aprobados=aprobados+CalcularAprobados(notas);
            }
            CalcularEstadisticas(cantidad,SumaNotas,ref Promedio, ref NotaMax, ref NotaMin);

            int desaprobados =cantidad-aprobados;
            double PorcentajeAprobados=((double )aprobados/cantidad)*100;
            double PorcentajeDesaprobados=((double)desaprobados/cantidad)*100;

            System.Console.WriteLine("=============RESULTADOS DEL EXAMEN=============");
            System.Console.WriteLine($"El promedio de las notas es {Promedio:F2}");
            System.Console.WriteLine($"La nota máxima es {NotaMax}");
            System.Console.WriteLine($"La nota mínima es {NotaMin}");
            System.Console.WriteLine($"La cantidad de aprobados es {aprobados}");
            System.Console.WriteLine($"La cantidad de desaprobados es {desaprobados}");
            System.Console.WriteLine($"El porcentaje de aprobados es {PorcentajeAprobados:F2}%");
            System.Console.WriteLine($"El porcentaje de desaprobados es {PorcentajeDesaprobados:F2}%");

            if (PorcentajeDesaprobados>75)
            {
                System.Console.WriteLine("[ALERTA] El nivel de desaprobados supera el 75%");
            }
        }
        static void CalcularEstadisticas(int c,double suma,ref double prom,ref double max, ref double min)
        {
            prom=suma/c;
        }
        static int CalcularAprobados(double NotaEvaluada)
        {
            if (NotaEvaluada>=12)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}