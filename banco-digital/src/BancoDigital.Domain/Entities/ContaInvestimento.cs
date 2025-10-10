namespace BancoDigital.Domain.Entities;

public class ContaInvestimento : Conta
{
    public override string Sacar(decimal valor)
    {
        var saldo = PegarSaldo();

        if (valor < 50)
            throw new ArgumentException("O valor mínimo para saque em Conta Investimento é de 50.");

        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (valor > saldo) throw new InvalidOperationException("Saldo insuficiente para o saque.");

        saldo -= valor;
        SetarSaldo(saldo);
        return $"Saque de {valor:C} realizado com sucesso. Novo saldo: {saldo:C}";
    }

    public override decimal CalcularRendimentoMensal(int meses)
    {
        var rendimento = 1.2;
        var lucro = 0.0m;
        var saldo = PegarSaldo();

        for (int i = 0; i < meses; i++)
        {
            lucro += saldo * (decimal)rendimento;
        }

        lucro -= lucro * 0.02m;

        return saldo + lucro;
    }
}
