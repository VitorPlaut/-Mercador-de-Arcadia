using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class PocaoMagica : ItemMagico
    {
        public string Efeito { get; set; }

        public PocaoMagica(string nome, double preco, Raridade raridade, string efeito)
            : base(nome, preco, raridade)
        {
            Efeito = efeito;
        }

        public override double CalcularPrecoFinal()
        {
            return Preco * 0.9;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Poção: {Nome} | Efeito: {Efeito} | Raridade: {NivelRaridade} | Preço Final: {CalcularPrecoFinal():C2}";
        }
    }
}
