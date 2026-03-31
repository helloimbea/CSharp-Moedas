using System;
using System.Globalization;
using static System.Console;

class Program
{
    /// <summary>
    /// Enum que representa as moedas disponíveis
    /// </summary>
    enum Moeda
    {
        USD = 1,
        EUR = 2,
        JPY = 3,
        GBP = 4
    }

    static void Main()
    {
        while (true)
        {
            Clear();
            WriteLine("=== Conversor de Moedas ===");

            // leitura do valor
            Write("Digite o valor em R$: ");
            decimal valor = decimal.Parse(ReadLine());

            // menu
            WriteLine("\nEscolha a moeda:");
            WriteLine("1 - Dólar ($)");
            WriteLine("2 - Euro (€)");
            WriteLine("3 - Iene (¥)");
            WriteLine("4 - Libra (£)");

            int opcao = int.Parse(ReadLine());

            Moeda moedaEscolhida = (Moeda)opcao;

            decimal convertido = Converter(valor, moedaEscolhida);

            // arredondamento
            convertido = Math.Round(convertido, 2);

            // formatação
            CultureInfo cultura = ObterCultura(moedaEscolhida);

            WriteLine($"\nValor convertido: {convertido.ToString("C", cultura)}");

            WriteLine("\nPressione ENTER para continuar...");
            ReadLine();
        }
    }

    /// <summary>
    /// Realiza a conversão de moeda
    /// </summary>
    static decimal Converter(decimal valor, Moeda destino)
    {
        switch (destino)
        {
            case Moeda.USD:
                return valor / 4.50m;

            case Moeda.EUR:
                return valor / 6.20m;

            case Moeda.JPY:
                return valor / 0.052m;

            case Moeda.GBP:
                return valor / 6.95m;

            default:
                return valor;
        }
    }

    /// <summary>
    /// Retorna a cultura correta para formatação
    /// </summary>
    static CultureInfo ObterCultura(Moeda moeda)
    {
        switch (moeda)
        {
            case Moeda.USD:
                return new CultureInfo("en-US");

            case Moeda.EUR:
                return new CultureInfo("fr-FR");

            case Moeda.JPY:
                return new CultureInfo("ja-JP");

            case Moeda.GBP:
                return new CultureInfo("en-GB");

            default:
                return new CultureInfo("pt-BR");
        }
    }
}