namespace BancoDigital.Domain.Entities;

public class ContaPoupanca : Conta
{
    public override string Sacar(decimal valor)
    {
        var saldo = PegarSaldo();

        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (valor > saldo) throw new InvalidOperationException("Saldo insuficiente para o saque.");

        saldo -= valor;
        SetarSaldo(saldo);
        return $"Saque de {valor:C} realizado com sucesso. Novo saldo: {saldo:C}";
    }

    public decimal CalcularRendimentoMensal(int meses)
    {
        var rendimento = 0.05;
        var saldo = PegarSaldo();

        for (int i = 0; i < meses; i++)
        {
            saldo += saldo * (decimal)rendimento;
        }

        return saldo;
    }
}
