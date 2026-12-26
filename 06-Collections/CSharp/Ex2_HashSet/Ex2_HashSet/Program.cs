using Ex2_HashSet.Entities;
using System;
using System.Collections.Generic;

namespace Ex2_HashSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashSet<Aluno> turma = new HashSet<Aluno>();
            // hashset é uma coleção que não permite duplicatas (utiliza Equals e GetHashCode)
            // não tem ordem garantida

            Aluno a1 = new Aluno("Murilo",5178);
            Aluno a2 = new Aluno("Alessandro", 5172);
            Aluno a3 = new Aluno("Bruno", 5177);
            Aluno a4 = new Aluno("Caio", 5177); // matricula igual ao a3
            Aluno a5 = new Aluno("Rodrigo", 5160);

            bool add1 = turma.Add(a1);
            bool add2 = turma.Add(a2);
            bool add3 = turma.Add(a3);
            bool add4 = turma.Add(a4); // aqui já captura o resultado real da tentativa
            bool add5 = turma.Add(a5);

            Console.WriteLine($"a1 adicionado? {add1}");
            Console.WriteLine($"a2 adicionado? {add2}");
            Console.WriteLine($"a3 adicionado? {add3}");
            Console.WriteLine($"a4 adicionado? {add4}"); // false, matrícula duplicada com a3
            Console.WriteLine($"a5 adicionado? {add5}");

            Console.WriteLine($"Total na turma: {turma.Count}"); // 4
        }
    }
}
