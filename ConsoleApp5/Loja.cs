using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class Loja
    {
        private List<ItemMagico> itens = new List<ItemMagico>();

        public void AdicionarItem(ItemMagico item)
        {
            itens.Add(item);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Item adicionado com sucesso!");
            Console.ResetColor();
        }

        public void ListarItens()
        {
            if (itens.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nenhum item cadastrado.");
                Console.ResetColor();
                return;
            }

            foreach (ItemMagico item in itens)
            {
                if (item.NivelRaridade == Raridade.Comum)
                    Console.ForegroundColor = ConsoleColor.Blue;

                else if (item.NivelRaridade == Raridade.Raro)
                    Console.ForegroundColor = ConsoleColor.DarkYellow;

                else if (item.NivelRaridade == Raridade.Epico)
                    Console.ForegroundColor = ConsoleColor.Magenta;

                else if (item.NivelRaridade == Raridade.Lendario)
                    Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine(item);

                Console.ResetColor();
            }
        }

        public void VenderItem(int id)
        {
            bool encontrado = false;

            foreach (ItemMagico item in itens)
            {
                if (item.Id == id)
                {
                    Console.ForegroundColor = ConsoleColor.Green; 
                    Console.WriteLine($"Item {item.Nome} vendido com sucesso!");
                    Console.ResetColor();
                    itens.Remove(item);
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Item não encontrado.");
                Console.ResetColor();
            }
        }
    }
}
