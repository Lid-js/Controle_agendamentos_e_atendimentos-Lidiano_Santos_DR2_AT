namespace lidiano_santos_DR2_AT.Resolucoes.Exe07;

public abstract class Servico : IAgendavel
{
    private string _nome;
    private string _categoria;
    private int _anoCriacao;
    private string _codigoServico;

    protected Servico(string nome, string categoria, int anoCriacao, string codigoServico)
    {
        _nome = nome;
        _categoria = categoria;
        AnoCriacao = anoCriacao;
        _codigoServico = codigoServico;
    }

    public string Nome { get { return _nome; } set { _nome = value; } }
    public string Categoria { get { return _categoria; } set { _categoria = value; } }

    public int AnoCriacao
    {
        get { return _anoCriacao; }
        set
        {
            if (value <= DateTime.Now.Year)
            {
                _anoCriacao = value;
            }
        }
    }

    public string CodigoServico { get { return _codigoServico; } set { _codigoServico = value; } }

    public abstract bool PodeAgendar();
    public abstract void RegistrarAgendamento();
    public abstract string DescreverDisponibilidade();

    // "Disponível", "Em Atendimento" ou "Reservado"
    public abstract string ObterEstado();

    public override string ToString()
    {
        return $"{_nome} [{_categoria}] - no catálogo desde {_anoCriacao} - código {_codigoServico}";
    }
}
