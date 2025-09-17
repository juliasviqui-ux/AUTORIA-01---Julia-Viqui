using System;

class Program
{
    static void Main()
    {
        // Definindo as taxas de câmbio (valores fictícios, altere conforme necessário)
        double taxaDolar = 5.25;  // 1 Real = 5.25 Dólares
        double taxaLibra = 6.45;  // 1 Real = 6.45 Libras Esterlinas
        double taxaEuro = 5.75;   // 1 Real = 5.75 Euros

        // Solicita o valor em Real
        Console.Write("Digite o valor em Real (R$): ");
        double valorReal = Convert.ToDouble(Console.ReadLine());

        // Calcula as conversões
        double valorDolar = valorReal / taxaDolar;
        double valorLibra = valorReal / taxaLibra;
        double valorEuro = valorReal / taxaEuro;

        // Exibe o resultado das conversões
        Console.WriteLine("\nResultado da conversão:");

        Console.WriteLine($"R$ {valorReal} em Dólares: US$ {valorDolar:F2}");
        Console.WriteLine($"R$ {valorReal} em Libras: £ {valorLibra:F2}");
        Console.WriteLine($"R$ {valorReal} em Euros: € {valorEuro:F2}");

        // Finaliza o programa
        Console.WriteLine("\nPressione qualquer tecla para sair.");
        Console.ReadKey();
    }
}
