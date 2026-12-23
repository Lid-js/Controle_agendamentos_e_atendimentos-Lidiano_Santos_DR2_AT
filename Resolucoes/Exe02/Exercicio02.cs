namespace lidiano_santos_DR2_AT.Resolucoes.Exe02;

public class Exercicio02
{
    public static void Executar()
    {
        // datas simplificadas: número do dia no ano 
        int diaEntrada = 40;
        int diaSaida = 47;
        double valorDiaria = 89.90;

        int diasHospedado = diaSaida - diaEntrada;
        double totalHospedagem = diasHospedado * valorDiaria;
        bool hospedagemLonga = diasHospedado > 5;

        Console.WriteLine($"O pet ficou {diasHospedado} dias hospedado. Total: R$ {totalHospedagem:F2}");
        Console.WriteLine($"Hospedagem longa (mais de 5 dias)? {hospedagemLonga}");
    }
}
