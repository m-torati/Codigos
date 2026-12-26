using System;
using System.Collections.Generic;
using Ex6_Generics.Entities;

namespace Ex6_Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Repositorio<Aluno> rep = new Repositorio<Aluno>();
                int contador = 1;
                Console.WriteLine("Digite o nome e a idade do aluno da seguinte forma: ");
                Console.WriteLine("Digite 'fim' para finalizar o programa\n"); 
                string dado="entrada";
                while(dado!="FIM")
                {
                    Console.Write($"{contador++}: ");
                    dado = Console.ReadLine();
                    if (dado == "fim" || dado == "FIM")
                        break;
                    else
                    {
                        Aluno aluno1 = new Aluno(dado);
                        rep.Adicionar(aluno1);
                    }
                    
                }
                Console.WriteLine();
                rep.Listar();

            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
