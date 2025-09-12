# Aprendendo C# - Exercícios Básicos

Olá! Este é o repositório de aprendizado de **Daniel Jorge** ([@Danieljorg-dev](https://github.com/Danieljorg-dev)). Aqui eu (Daniel) estou aprendendo C# do zero e compartilhando meus exercícios iniciais. Se você também está começando, espero que isso te ajude!

## 👋 Sobre este projeto

Este repositório contém exercícios simples que eu (Daniel) criei enquanto aprendo os conceitos básicos da linguagem C#. Cada exercício é projetado para iniciantes como eu e demonstra um conceito fundamental da linguagem.

## 🎯 Para quem é isso?

Este material é para pessoas que estão **começando do zero** na programação, **exatamente como eu**! É necessário saber lógica de programação e a configuração da IDE e ter instalado o .NET para executar os projetos para entender esses exercícios. Tudo será explicado passo a passo, de forma bem simples.

## 🤔 O que é programação?

Programação é como dar instruções para o computador. Assim como você dá instruções para montar um móvel (passo 1, passo 2, etc.), na programação você diz ao computador o que fazer através de comandos.

## 🚀 Como executar

1. Certifique-se de ter o .NET SDK instalado
2. Clone este repositório:
   ```bash
   github.com/Danieljorge-dev/Aprendendo-C-Sharp.git
   ```
3. Navegue até a pasta do projeto
4. Execute com o comando:

```bash
dotnet run
```

## 📚 Índice dos Exercícios

1. [Variáveis](#exercício-1---variáveis)
2. [Operações Aritméticas](#exercício-2---operações-aritméticas)
3. [Strings](#exercício-3---strings)
4. [Entrada do Usuário](#exercício-4---entrada-do-usuário)

## Exercício 1 - Variáveis

Este exercício demonstra como declarar e usar variáveis de diferentes tipos em C#.

### O que é uma variável?

Uma variável é como uma caixa onde você pode guardar informações. Cada caixa tem um nome (como "idade" ou "nome") e pode guardar um tipo específico de informação.

### Código:
```csharp
using System;

namespace CursoCSharp.Exercicios;

class Ex1_Variaveis
{
    public static void Executar()
    {
        // Exercício 1: Declarando variáveis
        Console.WriteLine("=== Exercício 1: Declarando Variáveis ===");
        
        // Declarando variáveis de diferentes tipos
        int idade;
        string nome;
        bool estaChovendo;
        float altura;
        char inicial;
        
        // Atribuindo valores às variáveis
        idade = 25;
        nome = "João";
        estaChovendo = false;
        altura = 1.75f;
        inicial = 'J';
        
        // Mostrando os valores
        Console.WriteLine("Nome: " + nome);
        Console.WriteLine("Idade: " + idade);
        Console.WriteLine("Está chovendo? " + estaChovendo);
        Console.WriteLine("Altura: " + altura + "m");
        Console.WriteLine("Inicial do nome: " + inicial);
        
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
```

### Explicando linha por linha:

1. `int idade;` - Criamos uma caixa chamada "idade" que só pode guardar números inteiros
2. `string nome;` - Criamos uma caixa chamada "nome" que guarda textos
3. `bool estaChovendo;` - Criamos uma caixa que guarda apenas "verdadeiro" ou "falso"
4. `float altura;` - Criamos uma caixa para números com casas decimais
5. `char inicial;` - Criamos uma caixa para guardar apenas um caractere

### Conceitos abordados:
- Declaração de variáveis (`int`, `string`, `bool`, `float`, `char`)
- Atribuição de valores
- Concatenação de strings para exibir valores

## Exercício 2 - Operações Aritméticas

Este exercício mostra como realizar operações matemáticas básicas em C#.

### Por que fazer contas no computador?

Você pode usar o computador para fazer contas automaticamente, como calcular a média de notas, o valor total de uma compra, etc.

### Código:
```csharp
using System;

namespace CursoCSharp.Exercicios;

class Ex2_OperacoesAritmeticas
{
    public static void Executar()
    {
        // Exercício 2: Operações Aritméticas
        Console.WriteLine("=== Exercício 2: Operações Aritméticas ===");
        
        // Declarando variáveis
        int numero1;
        int numero2;
        int soma;
        int subtracao;
        int multiplicacao;
        int divisao;
        
        // Atribuindo valores
        numero1 = 10;
        numero2 = 5;
        
        // Fazendo operações
        soma = numero1 + numero2;
        subtracao = numero1 - numero2;
        multiplicacao = numero1 * numero2;
        divisao = numero1 / numero2;
        
        // Mostrando resultados
        Console.WriteLine("Números: " + numero1 + " e " + numero2);
        Console.WriteLine("Soma: " + soma);
        Console.WriteLine("Subtração: " + subtracao);
        Console.WriteLine("Multiplicação: " + multiplicacao);
        Console.WriteLine("Divisão: " + divisao);
        
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
```

### Explicando linha por linha:

1. Criamos caixas (variáveis) para guardar os números e os resultados
2. Colocamos valores nas caixas "numero1" e "numero2"
3. Fazemos as contas e guardamos os resultados em outras caixas
4. Mostramos os resultados na tela

### Conceitos abordados:
- Operadores aritméticos (`+`, `-`, `*`, `/`)
- Ordem de declaração, atribuição e uso de variáveis
- Exibição de resultados de cálculos

## Exercício 3 - Strings

Este exercício demonstra como trabalhar com textos (strings) em C#.

### O que são strings?

Strings são textos. Tudo que está entre aspas ("") é uma string. Você pode juntar textos para formar mensagens maiores.

### Código:
```csharp
using System;

namespace CursoCSharp.Exercicios;

class Ex3_Strings
{
    public static void Executar()
    {
        // Exercício 3: Concatenação e Interpolação de Strings
        Console.WriteLine("=== Exercício 3: Strings ===");
        
        // Declarando variáveis
        string primeiroNome;
        string sobrenome;
        string nomeCompleto;
        
        // Atribuindo valores
        primeiroNome = "Maria";
        sobrenome = "Silva";
        
        // Concatenando strings
        nomeCompleto = primeiroNome + " " + sobrenome;
        
        // Mostrando resultado
        Console.WriteLine("Nome completo: " + nomeCompleto);
        
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
```

### Explicando linha por linha:

1. `string primeiroNome;` - Criamos uma caixa para guardar o primeiro nome
2. `string sobrenome;` - Criamos uma caixa para guardar o sobrenome
3. `nomeCompleto = primeiroNome + " " + sobrenome;` - Juntamos os textos com um espaço no meio
4. `" "` - Isso é um espaço entre o nome e o sobrenome

### Conceitos abordados:
- Manipulação de strings
- Concatenação de textos usando o operador `+`
- Criação de mensagens combinando textos

## Exercício 4 - Entrada do Usuário

Este exercício mostra como receber dados do usuário através do teclado.

### Por que pedir informações ao usuário?

Em programas reais, você precisa pedir informações para o usuário, como nome, idade, opções, etc. Este exercício mostra como fazer isso.

### Código:
```csharp
using System;

namespace CursoCSharp.Exercicios;

class Ex4_EntradaUsuario
{
    public static void Executar()
    {
        // Exercício 4: Entrada do Usuário
        Console.WriteLine("=== Exercício 4: Entrada do Usuário ===");
        
        // Declarando variáveis
        string nomeUsuario;
        string idadeStr;
        int idadeUsuario;
        
        // Pedindo informações ao usuário
        Console.Write("Digite seu nome: ");
        nomeUsuario = Console.ReadLine() ?? "";
        
        Console.Write("Digite sua idade: ");
        idadeStr = Console.ReadLine() ?? "0";
        
        // Convertendo string para número
        idadeUsuario = Convert.ToInt32(idadeStr);
        
        // Mostrando mensagem
        Console.WriteLine("Olá, " + nomeUsuario + "! Você tem " + idadeUsuario + " anos.");
        
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
```

### Explicando linha por linha:

1. `Console.Write("Digite seu nome: ");` - Mostra uma mensagem pedindo o nome
2. `nomeUsuario = Console.ReadLine() ?? "";` - Espera o usuário digitar algo e apertar Enter
3. `Console.ReadLine() ?? "0";` - O `?? ""` evita erros se o usuário não digitar nada
4. `Convert.ToInt32(idadeStr);` - Transforma o texto da idade em número

### Conceitos abordados:
- Recebimento de entrada do usuário com `Console.ReadLine()`
- Conversão de tipos (`Convert.ToInt32`)
- Tratamento básico de valores nulos com operador `??`

## 🎯 Conceitos Fundamentais do C# - Explicados de Forma Simples

### Estrutura Básica

Vamos entender linha por linha da estrutura básica de um programa C#:

```csharp
using System;  // Importa bibliotecas

namespace NomeDoProjeto  // Organiza o código
{
    class NomeDaClasse  // Define uma classe
    {
        static void Main(string[] args)  // Ponto de entrada
        {
            // Seu código aqui
        }
    }
}
```

**Explicando cada parte:**

1. `using System;` - É como importar ferramentas que vamos usar. "System" tem comandos básicos como mostrar mensagens na tela.

2. `namespace NomeDoProjeto` - É como dar um nome para nossa caixa de ferramentas. Ajuda a organizar o código.

3. `class NomeDaClasse` - Uma classe é como um modelo ou molde. É onde colocamos nosso código.

4. `static void Main(string[] args)` - Esta é a primeira função que o computador executa. É o ponto de partida do programa.

5. `{ }` - As chaves delimitam onde começa e termina cada parte do código.

### Tipos de Variáveis

Cada caixa (variável) pode guardar apenas um tipo específico de informação:

- `int` - Números inteiros (ex: 5, -3, 100)
  ```csharp
  int idade = 25;  // Guarda o número 25
  ```

- `float` - Números com casas decimais (ex: 3.14, -2.5)
  ```csharp
  float altura = 1.75f;  // Guarda 1.75 (o 'f' no final é importante)
  ```

- `string` - Textos (ex: "Olá", "C# é legal")
  ```csharp
  string nome = "João";  // Guarda o texto "João"
  ```

- `bool` - Valores verdadeiro/falso (true ou false)
  ```csharp
  bool estaChovendo = false;  // Guarda o valor falso
  ```

- `char` - Caracteres únicos (ex: 'A', 'z', '5')
  ```csharp
  char inicial = 'J';  // Guarda apenas o caractere 'J'
  ```

### Operações Comuns

- Atribuição: `=`
  ```csharp
  int numero = 10;  // Coloca o valor 10 na caixa "numero"
  ```

- Adição: `+`
  ```csharp
  int soma = 5 + 3;  // soma recebe o valor 8
  ```

- Subtração: `-`
  ```csharp
  int diferenca = 10 - 4;  // diferenca recebe o valor 6
  ```

- Multiplicação: `*`
  ```csharp
  int produto = 3 * 4;  // produto recebe o valor 12
  ```

- Divisão: `/`
  ```csharp
  int quociente = 15 / 3;  // quociente recebe o valor 5
  ```

- Concatenação de strings: `+`
  ```csharp
  string mensagem = "Olá " + "mundo!";  // mensagem recebe "Olá mundo!"
  ```

## 📝 Dicas para Iniciantes (como eu!)

1. **Comece devagar** - Entenda cada linha de código (eu também estou aprendendo!)
2. **Pratique bastante** - Faça pequenos testes
3. **Erros são normais** - Eles ajudam a aprender (eu também já errei e vou errar muito!)
4. **Use nomes descritivos** - Para variáveis e funções
5. **Comente seu código** - Ajuda a entender depois

## 🛠️ Como Mudar de Exercício

Para executar um exercício diferente, modifique o arquivo `Program.cs`:

```csharp
// Para executar o exercício 2, mude esta linha:
Exercicios.Ex1_Variaveis.Executar();

// Para:
Exercicios.Ex2_OperacoesAritmeticas.Executar();
```

## 💡 Como criar seu próprio exercício

Vamos criar juntos um exercício simples que combina tudo que aprendemos:

### Exemplo: Calculadora de IMC

```csharp
using System;

namespace CursoCSharp.Exercicios;

class MeuExercicio
{
    public static void Executar()
    {
        Console.WriteLine("=== Calculadora de IMC ===");
        
        // Pedindo informações ao usuário
        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine() ?? "";
        
        Console.Write("Digite sua altura (em metros): ");
        string alturaStr = Console.ReadLine() ?? "0";
        float altura = Convert.ToSingle(alturaStr);
        
        Console.Write("Digite seu peso (em kg): ");
        string pesoStr = Console.ReadLine() ?? "0";
        float peso = Convert.ToSingle(pesoStr);
        
        // Calculando IMC
        float imc = peso / (altura * altura);
        
        // Mostrando resultado
        Console.WriteLine();
        Console.WriteLine("Olá, " + nome + "!");
        Console.WriteLine("Seu IMC é: " + imc);
        Console.WriteLine("Altura: " + altura + "m");
        Console.WriteLine("Peso: " + peso + "kg");
        
        Console.WriteLine();
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadLine();
    }
}
```

Para executar este exercício, você precisaria:
1. Criar um novo arquivo `.cs` na pasta Exercicios
2. Colar este código
3. Modificar o `Program.cs` para chamar `Exercicios.MeuExercicio.Executar();`

## 🤝 Quer contribuir?

Se você também está aprendendo C# e quer contribuir com este repositório:

### Como criar um novo exercício:
1. Crie um novo arquivo na pasta `Exercicios` com nome como `Ex5_NomeDoExercicio.cs`
2. Siga o padrão dos exercícios existentes
3. Use a estrutura básica:
   ```csharp
   using System;
   
   namespace CursoCSharp.Exercicios;
   
   class Ex5_NomeDoExercicio
   {
       public static void Executar()
       {
           // Seu código aqui
       }
   }
   ```
4. Teste seu exercício modificando o `Program.cs`
5. Faça um pull request

### Diretrizes para contribuições:
- Mantenha o código simples e bem comentado
- Use nomes de variáveis descritivos
- Explique o que seu código faz
- Siga o mesmo estilo dos exercícios existentes

## 🎓 Recursos Adicionais

### Playlist de Lógica de Programação
Se você quiser reforçar sua base em lógica de programação, recomendo esta excelente playlist:

[![Lógica de Programação](https://img.youtube.com/vi/JaTf3dhx464/0.jpg)](https://www.youtube.com/watch?v=JaTf3dhx464&list=PLfdDa19nz5SpJMLiGkRSctLH7QBr44goY)

- [Playlist de Lógica de Programação](https://www.youtube.com/watch?v=JaTf3dhx464&list=PLfdDa19nz5SpJMLiGkRSctLH7QBr44goY)

[![Instalação do .NET FRAMEWORK](https://www.google.com/imgres?q=instalar%20o%20.net%20C%23&imgurl=https%3A%2F%2Fdkrn4sk0rn31v.cloudfront.net%2Fuploads%2F2022%2F05%2Fcomo-instalar-o-csharp-e-nosso-primeiro-exemplo.png&imgrefurl=https%3A%2F%2Fwww.treinaweb.com.br%2Fblog%2Fcomo-instalar-o-csharp-e-nosso-primeiro-exemplo&docid=emCFEkpJQz73BM&tbnid=2h_dEs4ioQlpJM&vet=12ahUKEwjapKeUqdSPAxU4q5UCHeSVAkcQM3oECB0QAA..i&w=1366&h=768&hcb=2&ved=2ahUKEwjapKeUqdSPAxU4q5UCHeSVAkcQM3oECB0QAA)

- [Link do tutorial para instalar o .NET FRAMEWORK](https://www.youtube.com/watch?v=7rmVRVRP3F0)


### Outros recursos úteis:
- Documentação oficial do C#: https://docs.microsoft.com/pt-br/dotnet/csharp/
- Tutoriais interativos: https://dotnet.microsoft.com/learn/csharp


## 🌟 Próximos Passos

Depois de dominar estes exercícios, você pode aprender:
- Estruturas condicionais (`if`, `else`)
- Loops (`for`, `while`)
- Arrays (listas de valores)
- Funções (métodos)

---

<div align="center">
  
**👋 Oi, eu sou o Daniel ([@Danieljorg-dev](https://github.com/Danieljorg-dev))! Estou aprendendo C# e espero que isso te ajude também!**

**💡 Pratique bastante e divirta-se aprendendo C#!**

</div>
