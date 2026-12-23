namespace lidiano_santos_DR2_AT.Resolucoes.Exe07;

public interface IAgendavel
{
    bool PodeAgendar();

    // incluído na refatoração do Exe12: quem pode ser agendado também sabe registrar o agendamento
    void RegistrarAgendamento();
}
