using System; // Importa funcionalidades básicas, como entrada e saída no console

class CalculadoraSimples
{
    static void Main()
    {
        int opcao = 0; // Variável que guarda a opção escolhida pelo usuário

        // Loop principal que só termina quando o usuário escolher "Sair"
        do
        {
            Console.Clear(); // Limpa a tela a cada repetição
            Console.WriteLine("=== Calculadora Simples ===");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Módulo (resto da divisão)");
            Console.WriteLine("6 - Raiz Quadrada");
            Console.WriteLine("7 - Sair");
            Console.Write("Escolha uma opção: ");

            // Tenta converter a entrada do usuário para número inteiro
            bool entradaValida = int.TryParse(Console.ReadLine(), out opcao);

            if (!entradaValida) // Se não for número válido
            {
                Console.WriteLine("Opção inválida! Digite um número.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey(); // Espera o usuário pressionar uma tecla
                continue; // Volta ao início do loop
            }

            // Estrutura de decisão para escolher a operação
            switch (opcao)
            {
                case 1: // Soma
                    Console.Write("Digite o primeiro número: ");
                    double s1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double s2 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da soma = {s1 + s2}");
                    break;

                case 2: // Subtração
                    Console.Write("Digite o primeiro número: ");
                    double sub1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double sub2 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da subtração = {sub1 - sub2}");
                    break;

                case 3: // Multiplicação
                    Console.Write("Digite o primeiro número: ");
                    double m1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double m2 = double.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da multiplicação = {m1 * m2}");
                    break;

                case 4: // Divisão
                    Console.Write("Digite o primeiro número: ");
                    double d1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double d2 = double.Parse(Console.ReadLine());
                    if (d2 == 0) // Tratamento de erro: divisão por zero
                        Console.WriteLine("Erro: divisão por zero não é permitida!");
                    else
                        Console.WriteLine($"Resultado da divisão = {d1 / d2}");
                    break;

                case 5: // Módulo (resto da divisão)
                    Console.Write("Digite o primeiro número inteiro: ");
                    int mod1 = int.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número inteiro: ");
                    int mod2 = int.Parse(Console.ReadLine());
                    if (mod2 == 0) // Tratamento de erro: módulo por zero
                        Console.WriteLine("Erro: módulo por zero não é permitido!");
                    else
                        Console.WriteLine($"Resultado do módulo = {mod1 % mod2}");
                    break;

                case 6: // Raiz Quadrada
                    Console.Write("Digite um número: ");
                    double r = double.Parse(Console.ReadLine());
                    if (r < 0) // Tratamento de erro: raiz quadrada de número negativo
                        Console.WriteLine("Erro: não é possível calcular raiz quadrada de número negativo!");
                    else
                        Console.WriteLine($"Resultado da raiz quadrada = {Math.Sqrt(r)}");
                    break;

                case 7: // Sair
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default: // Caso o usuário digite um número fora das opções
                    Console.WriteLine("Opção inválida! Escolha entre 1 e 7.");
                    break;
            }

            // Se não for a opção de sair, espera o usuário pressionar uma tecla
            if (opcao != 7)
            {
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcao != 7); // Repete até que a opção escolhida seja "7 - Sair"
    }
}