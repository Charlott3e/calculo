using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Digite o primeiro numero");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo");
        int num2 = int.Parse(Console.ReadLine());
        int soma = num1 + num2;
        Console.WriteLine("O resultado e" + soma);
    }
}

