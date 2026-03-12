using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class ArmaMagica : ItemMagico
    {
        public int Dano { get; set; }

        public ArmaMagica(string nome, double preco, Raridade raridade, int dano) : base(nome, preco, raridade)
        {
            Dano = dano;
        }

        public override double CalcularPrecoFinal()
        {
            return Preco * 1.05;
        }

        public override string ToString()
        {
            return base.ToString() + " | Dano: " + Dano;
        }
    }
}
