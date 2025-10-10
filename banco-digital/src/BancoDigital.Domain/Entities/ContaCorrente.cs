namespace BancoDigital.Domain.Entities;

public class ContaCorrente : Conta
{
    public override string Sacar(decimal valor)
    {
        var limite = 500;
        var saldo = PegarSaldo();

        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (valor > saldo + limite) throw new InvalidOperationException("Saldo insuficiente para o saque.");
        else Console.WriteLine("Você entrou no seu cheque especial.");
            
        saldo -= valor + 2;
        SetarSaldo(saldo);
        return $"Saque de {valor:C} realizado com sucesso. Novo saldo: {saldo:C}";
    }
}

