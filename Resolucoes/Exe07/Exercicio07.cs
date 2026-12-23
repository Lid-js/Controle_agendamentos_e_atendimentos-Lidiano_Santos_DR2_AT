namespace lidiano_santos_DR2_AT.Resolucoes.Exe07;

public class Exercicio07
{
    // is com padrão: fica mais legível quando o objeto convertido só é usado ali dentro do if.
    public static void MostrarEstacaoComIs(Servico servico)
    {
        if (servico is ServicoEstetica estetica)
        {
            Console.WriteLine($"{servico.Nome} é feito na estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome} não usa estação de atendimento");
        }
    }

    // as + null: fica mais legível quando a variável convertida vai ser usada em vários pontos depois.
    public static void MostrarEstacaoComAs(Servico servico)
    {
        ServicoEstetica estetica = servico as ServicoEstetica;
        if (estetica != null)
        {
            Console.WriteLine($"{servico.Nome} é feito na estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome} não usa estação de atendimento");
        }
    }

    public static void Executar()
    {
        Servico banho = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2019, "7891000100011", "C1-P02");
        Servico hotel = new ServicoHospedagem("Hotelzinho Diária", "Hospedagem", 2021, "7891000100028", DateTime.Today.AddDays(5));

        MostrarEstacaoComIs(banho);
        MostrarEstacaoComIs(hotel);
        MostrarEstacaoComAs(banho);
        MostrarEstacaoComAs(hotel);

        Console.WriteLine($"{banho.Nome}: {banho.DescreverDisponibilidade()}");
        Console.WriteLine($"{hotel.Nome}: {hotel.DescreverDisponibilidade()}");
    }
}
