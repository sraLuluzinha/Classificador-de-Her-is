using System;

namespace JogoDeHerois
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BEM-VINDO AO JOGO DE HERÓIS ===\n");

            
            Heroi heroi1 = new Heroi("Gandalf", 300, "mago");
            Heroi heroi2 = new Heroi("Aragorn", 35, "guerreiro");
            Heroi heroi3 = new Heroi("Liu Kang", 28, "monge");
            Heroi heroi4 = new Heroi("Naruto", 17, "ninja");

            
            Heroi[] herois = { heroi1, heroi2, heroi3, heroi4 };

            
            for (int i = 0; i < herois.Length; i++)
            {
                herois[i].ExibirInformacoes();
                herois[i].Atacar();
                Console.WriteLine();
            }

           
            Console.WriteLine("\n--- Crie seu próprio herói! ---");
            Console.Write("Digite o nome do herói: ");
            string nome = Console.ReadLine();

            Console.Write("Digite a idade do herói: ");
            int idade = int.Parse(Console.ReadLine());

            Console.Write("Digite o tipo (mago, guerreiro, monge, ninja): ");
            string tipo = Console.ReadLine();

            Heroi heroiPersonalizado = new Heroi(nome, idade, tipo);
            
            Console.WriteLine("\nSeu herói foi criado!");
            heroiPersonalizado.ExibirInformacoes();
            heroiPersonalizado.Atacar();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}