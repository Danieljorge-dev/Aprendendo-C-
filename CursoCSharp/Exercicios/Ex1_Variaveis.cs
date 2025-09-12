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