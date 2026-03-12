using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class PergaminhoMagico : ItemMagico
    {
        public string Efeito { get; set; }

        public string TipoMagia { get; set; }

        public PergaminhoMagico(string nome, double preco, Raridade raridade, string tipoMagia) :  base(nome, preco, raridade)
        {
            TipoMagia = tipoMagia;
        }

        public override string ToString()
        {
            return base.ToString() + " | Magia: " + TipoMagia;
        }
    }
}
