namespace lidiano_santos_DR2_AT.Resolucoes.Exe06;

public class Exercicio06
{
    public static void Executar()
    {
        Servico banho = new Servico("Banho e Tosa Completo", "Estética", 2019, "7891000100011");
        Console.WriteLine(banho);

        banho.AnoCriacao = 2099;
        Console.WriteLine($"Ano depois de tentar colocar 2099: {banho.AnoCriacao}");

        banho.AnoCriacao = 2020;
        Console.WriteLine($"Ano depois de colocar 2020: {banho.AnoCriacao}");
    }
}
