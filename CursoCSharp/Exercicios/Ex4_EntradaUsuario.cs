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