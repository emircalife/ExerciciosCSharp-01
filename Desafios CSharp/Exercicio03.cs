namespace Desafios_CSharp;

public class Exercicio03
{
    /*
    static void Main(string[] args)
    {
        Boolean calcular = true;

        while (calcular)
        {
            Console.Write("Deseja Sair? 'X' ");
            string opcao = Console.ReadLine();

            if (opcao == "X")
            {
                Console.WriteLine("Encerrando o programa...");
                break;
            }

            Console.Write("Digite um número: ");
            double numero1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite outro número: ");
            double numero2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Operação (+ - * / M): ");
            string Operacao = Console.ReadLine().ToUpper();

            double Resultado;

            Exercicio03 exercicio = new Exercicio03();

            switch (Operacao)
            {
                case "+":
                    Resultado = exercicio.Somar(numero1, numero2);
                    break;
                case "-":
                    Resultado = exercicio.Subtrair(numero1, numero2);
                    break;
                case "*":
                    Resultado = exercicio.Multiplicar(numero1, numero2);
                    break;
                case "/":
                    Resultado = exercicio.Dividir(numero1, numero2);
                    break;
                case "M":
                    Resultado = exercicio.Media(numero1, numero2);
                    break;
                default:
                    Console.WriteLine("Operação inválida!");
                    return;
            }

            Console.WriteLine($"Resultado: {Resultado}");
        }
    }

    public double Somar(double numero1, double numero2)
    {
        return numero1 + numero2;
    }
    public double Subtrair(double numero1, double numero2)
    {
        return numero1 - numero2;
    }

    public double Multiplicar(double numero1, double numero2)
    {
        return numero1 * numero2;
    }

    public double Dividir(double numero1, double numero2)
    {
        if (numero2 == 0)
        {
            Console.WriteLine("Número 2 é inválido!");
            return 0;
        }

        return numero1 / numero2;
    }
    public double Media(double numero1, double numero2)
    {
        return (numero1 + numero2) / 2;
    }
    */
}