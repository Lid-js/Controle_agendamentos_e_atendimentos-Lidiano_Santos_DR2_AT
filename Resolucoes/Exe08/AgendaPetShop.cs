// a hierarquia Servico fica na pasta Exe07, aqui só uso com o using
using lidiano_santos_DR2_AT.Resolucoes.Exe07;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe08;

public class AgendaPetShop
{
    private List<Servico> _servicos = new List<Servico>();

    public event Action<Servico> NotificarIndisponibilidade;

    public void Adicionar(Servico servico)
    {
        _servicos.Add(servico);
    }

    public void Percorrer()
    {
        foreach (Servico servico in _servicos)
        {
            Console.WriteLine($"{servico.Nome}: {servico.DescreverDisponibilidade()}");

            if (!servico.PodeAgendar())
            {
                NotificarIndisponibilidade?.Invoke(servico);
            }
        }
    }
}
