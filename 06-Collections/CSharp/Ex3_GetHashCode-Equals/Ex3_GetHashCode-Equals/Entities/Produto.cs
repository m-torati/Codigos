namespace Ex3_GetHashCode_Equals.Entities
{
    class Produto
    {
        public string Nome { get; set; }
        public int Codigo { get; set; }
        public Produto(int codigo, string nome)
        {
            Nome = nome;
            Codigo = codigo;
        }

        public override bool Equals(object obj)
        {
            if(obj is Produto outro)
                return this.Codigo == outro.Codigo;
            return false;
        }

        public override int GetHashCode() => Codigo.GetHashCode();
    }
}
