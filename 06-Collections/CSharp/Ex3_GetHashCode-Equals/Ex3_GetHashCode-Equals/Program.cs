using System.Collections.Generic;
using Ex3_GetHashCode_Equals.Entities;
using System;

namespace Ex3_GetHashCode_Equals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<Produto> produtos = new HashSet<Produto>();


            Produto p1 = new Produto(01, "Carro");
            Produto p2 = new Produto(02, "Mouse");
            Produto p3 = new Produto(03, "Teclado");
            Produto p4 = new Produto(04, "Monitor");
            Produto p5 = new Produto(05, "Play Station 5");
            Produto p6 = new Produto(05, "Play Station 5");
            Produto[] listaProdutos = { p1, p2, p3, p4, p5, p6 };
            bool[] resultados = new bool[listaProdutos.Length];

            for (int i = 0; i < listaProdutos.Length; i++)
            {
                resultados[i] = produtos.Add(listaProdutos[i]);
                Console.WriteLine($"{listaProdutos[i].Nome} adicionado? {resultados[i]}");
            }

            Console.WriteLine($"Total: {produtos.Count}");
        }
    }
}
