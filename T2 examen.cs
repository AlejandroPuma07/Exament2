using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            arbol arbolEmpleados = new arbol();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n--- MENÚ EMPLEADOS ---");
                Console.WriteLine("1) Agregar");
                Console.WriteLine("2) Listar ( Código)");
                Console.WriteLine("3) Listar ( Antigüedad)");
                Console.WriteLine("4) Mayores de cierta Antigüedad");
                Console.WriteLine("5) Penúltimo");
                Console.WriteLine("9) Fin");
                Console.Write("Seleccione: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) continue;

                switch (opcion)
                {
                    case 1:
                        Console.Write("Código: ");
                        int cod = int.Parse(Console.ReadLine());
                        Console.Write("Nombre: ");
                        string nom = Console.ReadLine();
                        Console.Write("Antigüedad: ");
                        int ant = int.Parse(Console.ReadLine());
                        arbolEmpleados.Agrega(new Empleado { Codigo = cod, Nombre = nom, Antiguedad = ant });
                        break;
                    case 2:
                        arbolEmpleados.MuestraInCodigo();
                        break;
                    case 3:
                        arbolEmpleados.MuestraPosAntiguedad();
                        break;
                    case 4:
                        Console.Write("Ingrese antigüedad límite: ");
                        int lim = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Cantidad: {arbolEmpleados.MayoresA(lim)}");
                        break;
                    case 5:
                        Console.WriteLine($"Penúltimo: {arbolEmpleados.Penultimo()}");
                        break;
                }
            } while (opcion != 9);
        }
    }

}
    

