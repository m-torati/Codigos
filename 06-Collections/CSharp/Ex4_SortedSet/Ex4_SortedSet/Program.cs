using Ex4_SortedSet.Entities;
using System;
using System.Collections.Generic;

namespace Ex4_SortedSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Selecao> selecoes = new List<Selecao>
                {
                    new Selecao("FRA", "França", "I"),
                    new Selecao("BRA", "Brasil", "C"),
                    new Selecao("ESP", "Espanha", "H"),
                    new Selecao("NED", "Holanda", "F"),
                    new Selecao("POR", "Portugal", "K"),
                    new Selecao("ARG","Argentina","J"),
                    new Selecao("ENG","Inglaterra", "L"),
                    new Selecao("GER","Alemanha","E"),
                    new Selecao("MEX","México","A"),
                    new Selecao("RSA","África do Sul","A"),
                    new Selecao("KOR","Coreia do Sul","A"),
                    new Selecao("CZE","República Tcheca","A"),
                    new Selecao("MAR","Marrocos","C"),
                    new Selecao("HAI","Haiti","C"),
                    new Selecao("SCO","Escócia","C"),
                    new Selecao("CUW","Curaçao","E"),
                    new Selecao("CIV","Costa do Marfim","E"),
                    new Selecao("ECU","Equador","E"),
                    new Selecao("BEL","Bélgica","G"),
                    new Selecao("EGY","Egito","G"),
                    new Selecao("IRN","Iran","G"),
                    new Selecao("NZL","Nova Zelândia","G"),
                    new Selecao("SEN","Senegal","I"),
                    new Selecao("IRQ","Iraque","I"),
                    new Selecao("NOR","Noruega","I"),
                    new Selecao("COD","República Democrática do Congo","K"),
                    new Selecao("UZB","Uzbequistão","K"),
                    new Selecao("COL","Colômbia","K"),
                    new Selecao("CAN","Canadá","B"),
                    new Selecao("BIH","Bosnia","B"),
                    new Selecao("QAT","Catar","B"),
                    new Selecao("SUI","Suíça","B"),
                    new Selecao("USA","Estados Unidos","D"),
                    new Selecao("PAR","Paraguai","D"),
                    new Selecao("AUS","Austrália","D"),
                    new Selecao("TUR","Turquia","D"),
                    new Selecao("JPN","Japão","F"),
                    new Selecao("SWE","Suécia","F"),
                    new Selecao("TUN","Tunísia","F"),
                    new Selecao("CPV","Cabo Verde","H"),
                    new Selecao("KSA","Arábia Saudita","H"),
                    new Selecao("URU","Uruguai","H"),
                    new Selecao("ALG","Argélia","J"),
                    new Selecao("AUT","Áustria","J"),
                    new Selecao("JOR","Jordânia","J"),
                    new Selecao("CRO","Croácia","L"),
                    new Selecao("GHA","Ghana","L"),
                    new Selecao("PAN","Panamá","L"),
                    new Selecao("FWC","Fifa World Champion", "Z")
                }; // criacao das selecoes
            SortedSet<Selecao> colecaoOrdenada = new SortedSet<Selecao>();

            colecaoOrdenada.Add(BuscarPorSigla(selecoes, "BRA"));
            colecaoOrdenada.Add(BuscarPorSigla(selecoes, "SUI"));
            colecaoOrdenada.Add(BuscarPorSigla(selecoes, "ENG"));
            colecaoOrdenada.Add(BuscarPorSigla(selecoes, "ARG"));
            colecaoOrdenada.Add(BuscarPorSigla(selecoes, "FRA"));
            // adicione mais até ter uns 10, fora de ordem de propósito

            foreach (var selecao in colecaoOrdenada)
            {
                Console.WriteLine(selecao);
            }
        }

        static Selecao BuscarPorSigla(List<Selecao> lista, string sigla)
        {
            foreach (var s in lista)
            {
                if (s.Sigla == sigla)
                    return s;
            }
            return null;
        }
    }
}
