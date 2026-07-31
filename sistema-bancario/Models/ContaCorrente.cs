namespace sistema_bancario.Models;

public class ContaCorrente : Conta
{
    private readonly decimal _limite = 200;

    public ContaCorrente(string titular, decimal saldoInicial) : base(titular, saldoInicial)
    {
    }

    public override void Sacar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("O valor do saque deve ser maior que zero.");
            return;
        }
        
        if (valor <= Saldo + _limite)
        {
            Saldo -= valor;
        } else 
        {
            Console.WriteLine("Saldo e limite insuficientes para realizar o saque.");
        }
    }
}