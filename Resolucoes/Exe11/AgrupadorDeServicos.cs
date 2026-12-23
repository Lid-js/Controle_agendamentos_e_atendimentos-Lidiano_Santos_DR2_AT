using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

public static class AgrupadorDeServicos
{
    public static Dictionary<string, List<Servico>> AgruparPorCategoria(List<Servico> servicos)
    {
        Dictionary<string, List<Servico>> porCategoria = new Dictionary<string, List<Servico>>();

        foreach (Servico servico in servicos)
        {
            if (!porCategoria.ContainsKey(servico.Categoria))
            {
                porCategoria[servico.Categoria] = new List<Servico>();
            }
            porCategoria[servico.Categoria].Add(servico);
        }

        return porCategoria;
    }
}
