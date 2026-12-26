using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex5_HashSetSorted
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Random rnd = new Random();
            int contador = 0;
            HashSet<int> list1 = new HashSet<int>();
            SortedSet<int> list2 = new SortedSet<int>();
            while(contador<15)
            {
                int numero = rnd.Next(1, 101);
                list1.Add(numero);
                list2.Add(numero);
                contador++;
            }


            Console.WriteLine("LISTA 1 - HASH SET");
            foreach(var numero in list1)
            {
                Console.WriteLine(numero);
            }

            Console.WriteLine("\nLISTA 2 - SORTED SET");
            foreach (var numero in list2)
            {
                Console.WriteLine(numero);
            }
        }
    }
}
