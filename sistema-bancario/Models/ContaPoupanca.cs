namespace sistema_bancario.Models;

public class ContaPoupanca : Conta
{
    public ContaPoupanca(string titular, decimal saldoInicial) : base(titular, saldoInicial)
    {
    }

    public override void Sacar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("O valor do saque deve ser maior que zero.");
            return;
        }
        
        if (valor <= Saldo)
        {
            Saldo -= valor;
        } else 
        {
            Console.WriteLine("Saldo insuficientes para realizar o saque.");
        }
    }
}