
using BibliotecaConversao;
using Microsoft.VisualBasic;
using System;

class Program
{
    static void Main()
    {
        // Criando o objeto
        Conversor conversor = new Conversor();

        // Conversão de temperatura
        double fahrenheit =
            conversor.CelsiusParaFahrenheit(30);

        // Conversão de distância
        double quilometros =
            conversor.MetrosParaQuilometros(5000);

        Console.WriteLine("Conversões realizadas:");
        Console.WriteLine("30 Celsius = " + fahrenheit + " Fahrenheit");
        Console.WriteLine("5000 metros = " + quilometros + " quilômetros");
    }
}
