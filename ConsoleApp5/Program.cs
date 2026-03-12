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

                        preco = LerPreco();

                        dano = LerNumero("Dano: ");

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

                        Console.WriteLine("Nome: ");
                        nome = Console.ReadLine();

                        Console.WriteLine("Preço: ");
                        double.TryParse(Console.ReadLine(), out preco);

                        Console.WriteLine("Tipo de magia: ");
                        magia = Console.ReadLine();

                        raridade = LerRaridade();

                        loja.AdicionarItem(new PergaminhoMagico(nome, preco, raridade, magia));
                        break;

                    case 4:
                        loja.ListarItens();
                        break;

                    case 5:

                        int id = LerNumero("ID do item: ");
                        loja.VenderItem(id);

                        break;
                }
            }
        }

        static Raridade LerRaridade()
        {
            int r;

            while (true)
            {
                Console.WriteLine("Escolha a raridade:");
                Console.WriteLine("1 - Comum");
                Console.WriteLine("2 - Raro");
                Console.WriteLine("3 - Epico");
                Console.WriteLine("4 - Lendario");

                Console.WriteLine("Digite a opção:");

                if (int.TryParse(Console.ReadLine(), out r))
                {
                    if (r == 1)
                    {
                        return Raridade.Comum;
                    }
                    else if (r == 2)
                    {
                        return Raridade.Raro;
                    }
                    else if (r == 3)
                    {
                        return Raridade.Epico;
                    }
                    else if (r == 4)
                    {
                        return Raridade.Lendario;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Raridade inválida. Digite um número de 1 a 4.");
                Console.ResetColor();
            }
        }

        static double LerPreco()
        {
            double preco;

            Console.WriteLine("Preço: ");

            while (!double.TryParse(Console.ReadLine(), out preco) || preco < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Digite um preço válido (não negativo).");
                Console.ResetColor();

                Console.Write("Preço: ");
            }

            return preco;
        }

        static int LerNumero(string mensagem)
        {
            int valor;

            Console.WriteLine(mensagem);

            while (!int.TryParse(Console.ReadLine(), out valor) || valor < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Digite um número válido (não negativo).");
                Console.ResetColor();

                Console.WriteLine(mensagem);
            }

            return valor;
        }
    }
}
