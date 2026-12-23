using System.Text.Encodings.Web;
using System.Text.Json;
using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

public static class ArquivoServicos
{
    public static void Salvar(List<Servico> servicos, string caminho)
    {
        DadosPetShop dados = new DadosPetShop();
        foreach (Servico servico in servicos)
        {
            if (servico is ServicoEstetica estetica)
            {
                dados.Esteticas.Add(estetica);
            }
            else if (servico is ServicoHospedagem hospedagem)
            {
                dados.Hospedagens.Add(hospedagem);
            }
        }

        // o Encoder deixa os acentos legíveis no arquivo (sem \u00E9)
        JsonSerializerOptions opcoes = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        using (FileStream stream = File.Create(caminho))
        {
            JsonSerializer.Serialize(stream, dados, opcoes);
        }
    }

    public static List<Servico> Carregar(string caminho)
    {
        using (FileStream stream = File.OpenRead(caminho))
        {
            DadosPetShop dados = JsonSerializer.Deserialize<DadosPetShop>(stream);

            List<Servico> servicos = new List<Servico>();
            servicos.AddRange(dados.Esteticas);
            servicos.AddRange(dados.Hospedagens);
            return servicos;
        }
    }
}
