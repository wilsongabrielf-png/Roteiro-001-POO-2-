
namespace BibliotecaConversao
{
    public class Conversor
    {
        // Celsius para Fahrenheit
        public double CelsiusParaFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // Metros para quilômetros
        public double MetrosParaQuilometros(double metros)
        {
            return metros / 1000;
        }
    }
}
