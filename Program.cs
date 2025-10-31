using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana11_viernes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = new int[5];

            for (int i = 0; i < nums.Length; i++) 
            {
                Console.Write($"Ingrese número {i+1}: ");
                nums[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nLista de números: ");

            foreach (int i in nums)//sabes que almacename todos lo valor de aqui y almacenalos en la de su lado
            {
                Console.WriteLine(i+" ");//para dar espacio despues de cada resultado
            }
            Console.ReadLine();
        }
    }
}
