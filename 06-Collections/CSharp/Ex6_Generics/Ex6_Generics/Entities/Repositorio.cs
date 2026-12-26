using System;
using System.Collections.Generic;

namespace Ex6_Generics.Entities
{
    class Repositorio<T>
    {
        private List<T> alunos = new List<T>();

        public Repositorio() { }

        public void Adicionar(T item) {
            alunos.Add(item);
        }

        public void Remover(T item) {
            alunos.Remove(item);
        }

        public void Listar()
        {
            foreach(var item in alunos)
            {
                Console.WriteLine(item);
            }
        }
    }
}