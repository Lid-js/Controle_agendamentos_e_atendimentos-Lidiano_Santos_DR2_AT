using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

public static class CatalogoDeExemplo
{
    public static List<Servico> CriarServicos()
    {
        List<Servico> servicos = new List<Servico>();
        servicos.Add(new ServicoEstetica("Banho e Tosa Completo", "Estética", 2019, "7891000100011", "C1-P02"));
        servicos.Add(new ServicoEstetica("Hidratação de Pelos", "Estética", 2022, "7891000100035", "C2-P01"));
        servicos.Add(new ServicoEstetica("Tosa Higiênica", "Estética", 2017, "7891000100059", "C2-P04"));
        servicos.Add(new ServicoEstetica("Vacinação", "Veterinário", 2018, "7891000100066", "C3-P05"));
        servicos.Add(new ServicoHospedagem("Hotelzinho Diária", "Hospedagem", 2021, "7891000100028", DateTime.Today.AddDays(5)));
        servicos.Add(new ServicoHospedagem("Hospedagem de Férias", "Hospedagem", 2020, "7891000100042", DateTime.Today.AddDays(20)));
        return servicos;
    }
}
