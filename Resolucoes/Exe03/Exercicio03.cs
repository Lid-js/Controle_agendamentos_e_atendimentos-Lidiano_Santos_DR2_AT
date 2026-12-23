namespace lidiano_santos_DR2_AT.Resolucoes.Exe03;

public class Exercicio03
{
    public static void Executar()
    {
        double valorPorDia = 5.0;

        while (true)
        {
            Console.Write("Dias de atraso do tutor (-1 para encerrar): ");
            int diasAtraso = int.Parse(Console.ReadLine());
            if (diasAtraso == -1)
            {
                break;
            }

            Console.Write("Atrasos anteriores do tutor: ");
            int atrasosAnteriores = int.Parse(Console.ReadLine());

            double penalidade = diasAtraso * valorPorDia;
            if (atrasosAnteriores >= 2)
            {
                penalidade = penalidade * 2;
            }

            string situacao;
            if (atrasosAnteriores >= 3 || diasAtraso > 7)
            {
                situacao = "suspenso";
            }
            else if (diasAtraso > 0)
            {
                situacao = "em alerta";
            }
            else
            {
                situacao = "regular";
            }

            Console.WriteLine($"Penalidade: R$ {penalidade:F2} | Situação: {situacao}");
            Console.WriteLine();
        }

        Console.WriteLine("Fim do cálculo de penalidades.");
    }
}
