// o menu usa o que já foi feito: Exe07 (Servico), Exe09 (agendamento, exceção e validador) e Exe11 (busca, JSON e agrupamento)
using lidiano_santos_DR2_AT.Resolucoes.Exe07;
using lidiano_santos_DR2_AT.Resolucoes.Exe09;
using lidiano_santos_DR2_AT.Resolucoes.Exe11;

namespace lidiano_santos_DR2_AT.Resolucoes.Exe13;

public class MenuPetShop
{
    private List<Servico> _servicos = new List<Servico>();
    private ServicoAgendamento _agendamento = new ServicoAgendamento();
    private string _caminhoJson;

    public event EventHandler<ItemProcessadoEventArgs> ItemProcessado;

    public MenuPetShop(string caminhoJson)
    {
        _caminhoJson = caminhoJson;
    }

    private string LerTexto(string pergunta)
    {
        Console.Write(pergunta);
        string texto = Console.ReadLine();
        if (texto == null)
        {
            return null;
        }
        return texto.Trim();
    }

    private int LerInteiro(string pergunta)
    {
        while (true)
        {
            string texto = LerTexto(pergunta);
            if (texto == null)
            {
                return 0;
            }
            if (int.TryParse(texto, out int valor))
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro.");
        }
    }

    private string LerCodigoNovo()
    {
        while (true)
        {
            string texto = LerTexto("Código do serviço (13 números): ");
            if (texto == null)
            {
                return null;
            }
            if (!ValidadorCodigo.TryValidarCodigo(texto, out string codigo))
            {
                Console.WriteLine("Código inválido. Digite exatamente 13 números.");
            }
            else if (ConsultaServicos.EncontrarPorCodigo(_servicos, codigo) != null)
            {
                Console.WriteLine("Já existe um serviço com esse código.");
            }
            else
            {
                return codigo;
            }
        }
    }

    // os quatro atributos comuns de Servico, lidos num lugar só para os dois cadastros
    private (bool Ok, string Codigo, string Nome, string Categoria, int Ano) LerDadosComuns(string exemploCategoria)
    {
        string codigo = LerCodigoNovo();
        if (codigo == null)
        {
            return (false, "", "", "", 0);
        }
        string nome = LerTexto("Nome: ");
        string categoria = LerTexto($"Categoria (ex.: {exemploCategoria}): ");
        int ano = LerInteiro("Ano de inclusão no catálogo: ");
        return (true, codigo, nome, categoria, ano);
    }

    private void CadastrarEstetica()
    {
        var dados = LerDadosComuns("Estética");
        if (!dados.Ok)
        {
            return;
        }
        string estacao = LerTexto("Estação de atendimento (ex.: C1-P02): ");

        _servicos.Add(new ServicoEstetica(dados.Nome, dados.Categoria, dados.Ano, dados.Codigo, estacao));
        Console.WriteLine("Serviço de estética cadastrado!");
    }

    private void CadastrarHospedagem()
    {
        var dados = LerDadosComuns("Hospedagem");
        if (!dados.Ok)
        {
            return;
        }
        int dias = LerInteiro("Quantos dias até a data prevista de saída: ");

        _servicos.Add(new ServicoHospedagem(dados.Nome, dados.Categoria, dados.Ano, dados.Codigo, DateTime.Today.AddDays(dias)));
        Console.WriteLine("Serviço de hospedagem cadastrado!");
    }

    private void Listar()
    {
        if (_servicos.Count == 0)
        {
            Console.WriteLine("Nenhum serviço cadastrado.");
            return;
        }

        foreach (Servico servico in _servicos)
        {
            Console.WriteLine($"{servico}");
            Console.WriteLine($"    -> {servico.DescreverDisponibilidade()}");
        }
    }

    private void Agendar()
    {
        string codigo = LerTexto("Código do serviço a agendar: ");
        Servico encontrado = ConsultaServicos.EncontrarPorCodigo(_servicos, codigo);
        if (encontrado == null)
        {
            Console.WriteLine("Código não encontrado.");
            return;
        }

        try
        {
            _agendamento.Agendar(encontrado);
            ItemProcessado?.Invoke(this, new ItemProcessadoEventArgs(encontrado));
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Não foi possível agendar: {ex.Message}");
        }
    }

    private void Buscar()
    {
        string codigo = LerTexto("Código do serviço a buscar: ");
        ResultadoDisponibilidade resultado = ConsultaServicos.BuscarPorCodigo(_servicos, codigo);
        Console.WriteLine(ConsultaServicos.DescreverMensagem(resultado));
    }

    private void SalvarJson()
    {
        ArquivoServicos.Salvar(_servicos, _caminhoJson);
        Console.WriteLine($"Salvo em {_caminhoJson}");
    }

    private void CarregarJson()
    {
        if (!File.Exists(_caminhoJson))
        {
            Console.WriteLine("Ainda não existe arquivo salvo.");
            return;
        }
        _servicos = ArquivoServicos.Carregar(_caminhoJson);
        Console.WriteLine($"{_servicos.Count} serviço(s) carregado(s).");
    }

    private void ConsultarPorCategoria()
    {
        Dictionary<string, List<Servico>> porCategoria = AgrupadorDeServicos.AgruparPorCategoria(_servicos);
        if (porCategoria.Count == 0)
        {
            Console.WriteLine("Nenhum serviço cadastrado.");
            return;
        }

        foreach (KeyValuePair<string, List<Servico>> par in porCategoria)
        {
            Console.WriteLine($"{par.Key}: {par.Value.Count} serviço(s)");
            foreach (Servico servico in par.Value)
            {
                Console.WriteLine($"    - {servico.Nome}");
            }
        }
    }

    private void CarregarExemplos()
    {
        _servicos = CatalogoDeExemplo.CriarServicos();
        Console.WriteLine($"{_servicos.Count} serviço(s) de exemplo carregado(s).");
    }

    public void Executar()
    {
        int opcao = -1;
        while (opcao != 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== REDE DE PET SHOPS - AGENDAMENTOS ===");
            Console.WriteLine("-- Atendente --");
            Console.WriteLine("1 - Cadastrar serviço de estética");
            Console.WriteLine("2 - Cadastrar serviço de hospedagem");
            Console.WriteLine("3 - Salvar em JSON");
            Console.WriteLine("4 - Carregar do JSON");
            Console.WriteLine("5 - Carregar catálogo de exemplo");
            Console.WriteLine("-- Tutor do pet --");
            Console.WriteLine("6 - Listar serviços");
            Console.WriteLine("7 - Buscar por código");
            Console.WriteLine("8 - Serviços por categoria");
            Console.WriteLine("9 - Agendar um serviço");
            Console.WriteLine("0 - Sair");

            opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1: CadastrarEstetica(); break;
                case 2: CadastrarHospedagem(); break;
                case 3: SalvarJson(); break;
                case 4: CarregarJson(); break;
                case 5: CarregarExemplos(); break;
                case 6: Listar(); break;
                case 7: Buscar(); break;
                case 8: ConsultarPorCategoria(); break;
                case 9: Agendar(); break;
                case 0: Console.WriteLine("Até logo!"); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }
}
