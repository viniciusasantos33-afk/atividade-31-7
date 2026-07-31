namespace sistema_bancario.Models;

public abstract class Conta
{
    // Propriedades - Titular e Saldo
    
    // Encapsulamento
    
    // Propriedades
    public string Titular { get; set; }
    public decimal Saldo { get; protected set; }

    // Método Construtor
    protected Conta(string titular, decimal saldo)
    {
        Titular = titular;
        Saldo = saldo;
    }
    
    // Metódos
    
    public void Depositar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("O valor precisa ser positivo.");
        }

        Saldo += valor;
    }

    public abstract void Sacar(decimal valor);
}