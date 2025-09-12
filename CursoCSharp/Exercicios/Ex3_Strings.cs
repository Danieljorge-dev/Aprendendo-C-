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