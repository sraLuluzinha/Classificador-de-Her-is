# 🎮 Sistema de Heróis - Jogo de Aventura

Projeto desenvolvido para praticar conceitos fundamentais de Programação Orientada a Objetos (POO) em C#, criando um sistema de heróis de aventura com diferentes classes e habilidades de ataque.

## 📋 Sobre o Projeto

Este projeto consiste em uma aplicação console que simula heróis de um jogo de aventura. Cada herói possui características únicas e realiza ataques específicos baseados em sua classe.

## 🎯 Objetivo

Criar uma classe genérica que represente um herói de aventura, demonstrando o uso de:
- Variáveis
- Operadores
- Laços de repetição
- Estruturas de decisões
- Funções
- Classes e Objetos

## 🦸 Classes de Heróis

O sistema suporta quatro tipos de heróis, cada um com seu ataque característico:

| Tipo | Ataque |
|------|--------|
| 🧙 Mago | Usou magia |
| ⚔️ Guerreiro | Usou espada |
| 🥋 Monge | Usou artes marciais |
| 🥷 Ninja | Usou shuriken |

## 🛠️ Tecnologias Utilizadas

- **Linguagem:** C#
- **Framework:** .NET
- **Paradigma:** Programação Orientada a Objetos (POO)

## 📦 Estrutura do Projeto

```
JogoDeHerois/
│
├── Program.cs          # Arquivo principal com a classe Heroi e Main
└── README.md          # Documentação do projeto
```

## 🔧 Funcionalidades

### Classe Heroi

**Propriedades:**
- `Nome` (string): Nome do herói
- `Idade` (int): Idade do herói
- `Tipo` (string): Classe do herói (mago, guerreiro, monge, ninja)

**Métodos:**
- `Atacar()`: Executa o ataque específico baseado no tipo do herói
- `ExibirInformacoes()`: Mostra os dados do herói

## 🚀 Como Executar

### Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) instalado (versão 6.0 ou superior)

### Passos

1. Clone o repositório ou copie o código
```bash
git clone seu-repositorio
cd JogoDeHerois
```

2. Compile o projeto
```bash
dotnet build
```

3. Execute a aplicação
```bash
dotnet run
```

Ou compile e execute diretamente em um arquivo:
```bash
csc Program.cs
Program.exe
```

## 💻 Exemplo de Uso

```csharp
// Criando um herói
Heroi mago = new Heroi("Gandalf", 300, "mago");

// Exibindo informações
mago.ExibirInformacoes();

// Realizando ataque
mago.Atacar();
```

### Saída esperada:
```
--- Informações do Herói ---
Nome: Gandalf
Idade: 300
Tipo: mago

O mago atacou usando usou magia
```

## 📊 Exemplos de Saída

```
=== BEM-VINDO AO JOGO DE HERÓIS ===

--- Informações do Herói ---
Nome: Gandalf
Idade: 300
Tipo: mago
O mago atacou usando usou magia

--- Informações do Herói ---
Nome: Aragorn
Idade: 35
Tipo: guerreiro
O guerreiro atacou usando usou espada

--- Informações do Herói ---
Nome: Liu Kang
Idade: 28
Tipo: monge
O monge atacou usando usou artes marciais

--- Informações do Herói ---
Nome: Naruto
Idade: 17
Tipo: ninja
O ninja atacou usando usou shuriken
```

## 🎓 Conceitos Aplicados

### 1. **Programação Orientada a Objetos**
- Criação de classes
- Encapsulamento com propriedades
- Métodos de instância

### 2. **Estruturas de Controle**
- `switch/case` para lógica de decisão
- `for` para iteração em arrays

### 3. **Boas Práticas**
- Nomenclatura clara e descritiva
- Separação de responsabilidades
- Código modular e reutilizável

## 🔄 Possíveis Melhorias

- [ ] Adicionar sistema de pontos de vida (HP)
- [ ] Implementar sistema de níveis e experiência
- [ ] Criar diferentes tipos de ataques (básico, especial, ultimate)
- [ ] Adicionar sistema de defesa
- [ ] Implementar batalhas entre heróis
- [ ] Criar persistência de dados (salvar/carregar heróis)
- [ ] Adicionar interface gráfica

## 📝 Licença

Este projeto é livre para uso educacional e pessoal.

## 👤 Autor

Desenvolvido como parte de um desafio de programação para praticar conceitos de POO em C#.

---

⭐ Se este projeto foi útil para você, considere dar uma estrela!

**Divirta-se criando seus heróis! 🎮⚔️**
