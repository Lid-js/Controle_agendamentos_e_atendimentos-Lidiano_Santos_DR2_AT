using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

public class Exercicio11
{
    private static void DemonstrarAgrupamento(List<Servico> servicos)
    {
        Dictionary<string, List<Servico>> porCategoria = AgrupadorDeServicos.AgruparPorCategoria(servicos);

        string categoriaComMais = "";
        int maior = 0;
        foreach (KeyValuePair<string, List<Servico>> par in porCategoria)
        {
            Console.WriteLine($"{par.Key}: {par.Value.Count} serviço(s)");
            if (par.Value.Count > maior)
            {
                maior = par.Value.Count;
                categoriaComMais = par.Key;
            }
        }
        Console.WriteLine($"Categoria com mais serviços: {categoriaComMais} ({maior})");
    }

    private static void DemonstrarJson(List<Servico> servicos)
    {
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }
        string caminho = Path.Combine(pasta, "servicos.json");

        ArquivoServicos.Salvar(servicos, caminho);
        Console.WriteLine($"Arquivo salvo em: {caminho}");

        // segundo modo: lê o arquivo de volta e monta a lista de novo
        List<Servico> recarregados = ArquivoServicos.Carregar(caminho);
        Console.WriteLine($"Serviços salvos: {servicos.Count} | recarregados: {recarregados.Count}");
        foreach (Servico servico in recarregados)
        {
            Console.WriteLine($"  {servico}");
        }
    }

    private static void DemonstrarRecord(List<Servico> servicos)
    {
        // ocupa a estação da hidratação e lota o hotelzinho para aparecer os três estados
        servicos[1].RegistrarAgendamento();
        for (int i = 0; i < 4; i++)
        {
            servicos[4].RegistrarAgendamento();
        }

        Console.WriteLine(ConsultaServicos.DescreverMensagem(ConsultaServicos.BuscarPorCodigo(servicos, "7891000100011")));
        Console.WriteLine(ConsultaServicos.DescreverMensagem(ConsultaServicos.BuscarPorCodigo(servicos, "7891000100035")));
        Console.WriteLine(ConsultaServicos.DescreverMensagem(ConsultaServicos.BuscarPorCodigo(servicos, "7891000100028")));
        Console.WriteLine(ConsultaServicos.DescreverMensagem(ConsultaServicos.BuscarPorCodigo(servicos, "0000000000000")));
    }

    private static void DemonstrarLambdas(List<Servico> servicos)
    {
        Func<Servico, bool> ehEstetica = s => s.Categoria == "Estética";
        Action<Servico> imprimirResumo = s => Console.WriteLine($"  {s.AnoCriacao} - {s.Nome} ({s.CodigoServico})");

        List<Servico> filtrados = servicos.Where(ehEstetica).ToList();
        filtrados.Sort((a, b) => a.AnoCriacao.CompareTo(b.AnoCriacao));

        filtrados.ForEach(imprimirResumo);
    }

    public static void Executar()
    {
        List<Servico> servicos = CatalogoDeExemplo.CriarServicos();

        Console.WriteLine("--- 1. Agrupar por categoria ---");
        DemonstrarAgrupamento(servicos);
        Console.WriteLine("--- 2. JSON ---");
        DemonstrarJson(servicos);
        Console.WriteLine("--- 3. Record + switch ---");
        DemonstrarRecord(servicos);
        Console.WriteLine("--- 4. Lambdas (Estética, ordenado por ano) ---");
        DemonstrarLambdas(servicos);
    }
}
