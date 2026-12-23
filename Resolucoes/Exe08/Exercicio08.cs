using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe08;

public class Exercicio08
{
    private static int _avisos = 0;

    private static void AvisarIndisponivel(Servico servico)
    {
        _avisos++;
        Console.WriteLine($"   >> Aviso: o serviço de código {servico.CodigoServico} está indisponível!");
    }

    public static void Executar()
    {
        _avisos = 0;
        AgendaPetShop agenda = new AgendaPetShop();
        agenda.NotificarIndisponibilidade += AvisarIndisponivel;

        agenda.Adicionar(new ServicoEstetica("Banho e Tosa Completo", "Estética", 2019, "7891000100011", "C1-P02"));

        ServicoEstetica hidratacao = new ServicoEstetica("Hidratação de Pelos", "Estética", 2022, "7891000100035", "C2-P01");
        hidratacao.Ocupada = true;
        agenda.Adicionar(hidratacao);

        agenda.Adicionar(new ServicoHospedagem("Hotelzinho Diária", "Hospedagem", 2021, "7891000100028", DateTime.Today.AddDays(5)));

        // data no passado para ter uma hospedagem indisponível no teste
        agenda.Adicionar(new ServicoHospedagem("Hospedagem de Férias", "Hospedagem", 2020, "7891000100042", new DateTime(2025, 1, 10)));

        agenda.Percorrer();

        Console.WriteLine($"Total de avisos de indisponibilidade: {_avisos}");
    }
}
