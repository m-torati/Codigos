using Ex1_EqualsGetHashCode.Entities;
using System;

namespace Ex1_EqualsGetHashCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aluno aluno = new Aluno("Murilo", 5178);
            Aluno aluno1 = new Aluno("Alessandro", 5178);
            Console.WriteLine(aluno.Equals(aluno1)); // saida: true

            Aluno aluno2 = new Aluno("Bruno", 5199);
            Aluno aluno3 = new Aluno("Vanessa", 5172);
            Console.WriteLine(aluno2.Equals(aluno3)); // saida: false
        }
    }
}
