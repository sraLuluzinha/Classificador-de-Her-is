using System;

namespace JogoDeHerois
{
    
    class Heroi
    {
        
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Tipo { get; set; }

        
        public Heroi(string nome, int idade, string tipo)
        {
            Nome = nome;
            Idade = idade;
            Tipo = tipo;
        }

        
        public void Atacar()
        {
            string ataque = "";

            
            switch (Tipo.ToLower())
            {
                case "mago":
                    ataque = "usou magia";
                    break;
                case "guerreiro":
                    ataque = "usou espada";
                    break;
                case "monge":
                    ataque = "usou artes marciais";
                    break;
                case "ninja":
                    ataque = "usou shuriken";
                    break;
                default:
                    ataque = "usou um ataque básico";
                    break;
            }

            Console.WriteLine($"O {Tipo} atacou usando {ataque}");
        }

        
        public void ExibirInformacoes()
        {
            Console.WriteLine($"\n--- Informações do Herói ---");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Idade: {Idade}");
            Console.WriteLine($"Tipo: {Tipo}");
        }
    }


}