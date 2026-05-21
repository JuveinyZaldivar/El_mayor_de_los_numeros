using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_mayor_de_los_numeros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Porfavor ingrese el primer numero");
            int numero1 = int.Parse (Console.ReadLine());

            Console.WriteLine("Porfavor ingrese el segundo numero");
            int numero2 = int.Parse (Console.ReadLine());

            if (numero1 >= numero2)
            {
                Console.WriteLine("Primer numero es mayor");

            }

            else if (numero1 <= numero2)
            {
                Console.WriteLine("Segundo numero es mayor");

            }

            else
            {
                Console.WriteLine("Los numeros son iguales no hay ni mayor ni menor ");

            }

            
        }
    }
}
