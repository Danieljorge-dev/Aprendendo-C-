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