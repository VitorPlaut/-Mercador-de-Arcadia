using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp5;


class Program
{
    static void Main()
    {
        Loja loja = new Loja();
        int opcao = -1;

        string nome;
        double preco;
        int dano;
        string efeito;
        string magia;
        Raridade raridade;

        while (opcao != 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n===== LOJA MAGICA =====");
            Console.ResetColor();

            Console.WriteLine("1 - Cadastrar Arma");
            Console.WriteLine("2 - Cadastrar Poção");
            Console.WriteLine("3 - Cadastrar Pergaminho");
            Console.WriteLine("4 - Listar Itens");
            Console.WriteLine("5 - Vender Item");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha: ");

            string entrada = Console.ReadLine();


            if (!int.TryParse(entrada, out opcao))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Digite um número válido.");
                Console.ResetColor();

                opcao = -1;
            }
            else
            {
                switch (opcao)
                {
                    case 1:

                        Console.Write("Nome: ");
                        nome = Console.ReadLine();

                        Console.Write("Preço: ");
                        double.TryParse(Console.ReadLine(), out preco);

                        Console.Write("Dano: ");
                        int.TryParse(Console.ReadLine(), out dano);

                        raridade = LerRaridade();

                        loja.AdicionarItem(new ArmaMagica(nome, preco, raridade, dano));
                        break;

                    case 2:

                        Console.Write("Nome: ");
                        nome = Console.ReadLine();

                        Console.Write("Preço: ");
                        double.TryParse(Console.ReadLine(), out preco);

                        Console.Write("Efeito: ");
                        efeito = Console.ReadLine();

                        raridade = LerRaridade();

                        loja.AdicionarItem(new PocaoMagica(nome, preco, raridade, efeito));
                        break;

                    case 3:

                        Console.Write("Nome: ");
                        nome = Console.ReadLine();

                        Console.Write("Preço: ");
                        double.TryParse(Console.ReadLine(), out preco);

                        Console.Write("Tipo de magia: ");
                        magia = Console.ReadLine();

                        raridade = LerRaridade();

                        loja.AdicionarItem(new PergaminhoMagico(nome, preco, raridade, magia));
                        break;

                    case 4:
                        loja.ListarItens();
                        break;

                    case 5:

                        Console.Write("ID do item: ");
                        int id;

                        if (int.TryParse(Console.ReadLine(), out id))
                        {
                            loja.VenderItem(id);
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("ID inválido.");
                            Console.ResetColor();
                        }

                        break;
                }
            }
        }

            static Raridade LerRaridade()
        {
            Console.WriteLine("Escolha a raridade:");
            Console.WriteLine("1 - Comum");
            Console.WriteLine("2 - Raro");
            Console.WriteLine("3 - Epico");
            Console.WriteLine("4 - Lendario");

            int r;

            if (!int.TryParse(Console.ReadLine(), out r))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Raridade inválida.");
                Console.ResetColor();
                return Raridade.Comum;
            }

            if (r == 2)
            {
                return Raridade.Raro;
            }

            if (r == 3)
            {
                return Raridade.Epico;
            }

            if (r == 4)
            {
                return Raridade.Lendario;
            }

            return Raridade.Comum;
        }
    }
}