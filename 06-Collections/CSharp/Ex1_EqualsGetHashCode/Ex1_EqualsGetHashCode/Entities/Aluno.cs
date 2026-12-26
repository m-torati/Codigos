namespace Ex1_EqualsGetHashCode.Entities
{
    class Aluno
    {
        public string Nome { get; set; }
        public int Matricula { get; set; }
        public Aluno() { }
        public Aluno(string nome, int matricula)
        {
            Nome = nome;
            Matricula = matricula;
        }
        public override bool Equals(object obj)
        {
            if (obj is Aluno outro)
                return this.Matricula == outro.Matricula;
            return false;
        }
        public override int GetHashCode() => Matricula.GetHashCode();
    }
}
