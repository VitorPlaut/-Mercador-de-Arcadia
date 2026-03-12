using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class ItemMagico
    {
        private static int contador = 0;

        public int Id { get; private set; }
        public string Nome { get; set; }
        public double Preco { get; set; }
        public Raridade NivelRaridade { get; set; }

        public ItemMagico(string nome, double preco, Raridade raridade)
        {
            contador++;
            Id = contador;

            Nome = nome;
            Preco = preco;
            NivelRaridade = raridade;
        }

        public virtual double CalcularPrecoFinal()
        {
            return Preco;
        }

        public override string ToString()
        {
            return "ID: " + Id + " | Nome: " + Nome +   " | Raridade: " + NivelRaridade + " | Preço: " + CalcularPrecoFinal();
        }
    }
}
