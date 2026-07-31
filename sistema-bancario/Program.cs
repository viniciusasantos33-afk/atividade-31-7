using sistema_bancario.Models;

namespace sistema_bancario
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("--- BEM-VINDO AO SISTEMA BANCÁRIO ---\n");

            Console.Write("Qual o nome do titular? ");
            string nomeTitular = Console.ReadLine() ?? "Nome Padrão";

            decimal saldoInicial = LerDecimal("Qual o valor inicial para abertura das contas? R$ ");

            ContaCorrente contaCorrente = new ContaCorrente(nomeTitular, saldoInicial);
            ContaPoupanca contaPoupanca = new ContaPoupanca(nomeTitular, saldoInicial);

            bool executando = true;

            while (executando)
            {
                Console.Clear();
                Console.WriteLine($"--- SISTEMA BANCÁRIO | Titular: {nomeTitular} ---");
                Console.WriteLine($"Saldo Conta Corrente: R$ {contaCorrente.Saldo}");
                Console.WriteLine($"Saldo Conta Poupança: R$ {contaPoupanca.Saldo}");
                Console.WriteLine("\n---------------------------------------------\n");
                Console.WriteLine("1. Depositar em Conta Corrente");
                Console.WriteLine("2. Sacar de Conta Corrente");
                Console.WriteLine("3. Depositar em Conta Poupança");
                Console.WriteLine("4. Sacar de Conta Poupança");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                string? opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        decimal depositoContaCorrente = LerDecimal("\nValor do depósito (Conta Corrente): R$ ");
                        contaCorrente.Depositar(depositoContaCorrente);
                        break;

                    case "2":
                        decimal saqueContaCorrente = LerDecimal("\nValor do saque (Conta Corrente): R$ ");
                        contaCorrente.Sacar(saqueContaCorrente);
                        break;

                    case "3":
                        decimal depositoContaPoupanca = LerDecimal("\nValor do depósito (Conta Poupança): R$ ");
                        contaPoupanca.Depositar(depositoContaPoupanca);
                        break;

                    case "4":
                        decimal saqueContaPoupanca = LerDecimal("\nValor do saque (Conta Poupança): R$ ");
                        contaPoupanca.Sacar(saqueContaPoupanca);
                        break;

                    case "0":
                        executando = false;
                        Console.WriteLine("\nSaindo do sistema... Obrigado!");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida!");
                        break;
                }

                if (executando)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
        
        private static decimal LerDecimal(string mensagem)
        {
            decimal valor;
            Console.Write(mensagem);

            while (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.Write("O valor precisa ser maior que zero! Digite novamente: R$ ");
            }

            return valor;
        }
    }
}