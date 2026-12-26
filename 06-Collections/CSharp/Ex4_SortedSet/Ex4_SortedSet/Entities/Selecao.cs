using System;

namespace Ex4_SortedSet.Entities
{
    class Selecao : IComparable<Selecao>
    {
        
        public string Sigla { get; set; }
        public string Nome { get; set; }
        public string Grupo { get; set; }

        public Selecao(string sigla, string nome, string grupo)
        {
            Sigla = sigla;
            Nome = nome;
            Grupo = grupo;
        }
        

        public int CompareTo(Selecao other)
        {
            int comparaGrupo = this.Grupo.CompareTo(other.Grupo);
            if (comparaGrupo != 0)
                return comparaGrupo;
            return this.Nome.CompareTo(other.Nome);
        }

        public override string ToString() => $"{Sigla} - {Nome} (Grupo {Grupo})";
    }
}
