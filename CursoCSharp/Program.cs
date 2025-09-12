using System;

namespace CursoCSharp;

class Program
{
    static void Main(string[] args)
    {
        // Vamos executar apenas o primeiro exercício por enquanto
        Console.WriteLine("Executando Exercício 1: Variáveis");
        Console.WriteLine();
        
        Exercicios.Ex1_Variaveis.Executar();
        
        Console.WriteLine("Fim do programa. Pressione Enter para sair.");
        Console.ReadLine();
    }
}