namespace BancoDigital.Domain.Entities;

public class Conta
{
    public Guid Id { get; set; }
    public string Titular { get; set; }
    public string Numero { get; set; }
    public decimal Saldo { get; private set; }
    public int AgenciaId { get; set; }


    public decimal PegarSaldo()
    {
        return Saldo;
    }

    public void SetarSaldo(decimal valor)
    {
        Saldo = valor;
    }

    public string Extrato()
    {
        return $"Conta: {Numero}, Titular: {Titular}, Saldo: {Saldo:C}";
    }
    public string Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do depósito deve ser maior que zero.");

        Saldo += valor;
        return $"Depósito de {valor:C} realizado com sucesso. Novo saldo: {Saldo:C}";
    }

    public virtual string Sacar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (valor > Saldo)
            throw new InvalidOperationException("Saldo insuficiente para o saque.");

        Saldo -= valor;
        return $"Saque de {valor:C} realizado com sucesso. Novo saldo: {Saldo:C}";
    }

    public virtual decimal CalcularRendimentoMensal(int meses)
    {
        return Saldo * 0.1m;
    }
}
