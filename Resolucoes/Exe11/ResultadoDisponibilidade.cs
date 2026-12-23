namespace lidiano_santos_DR2_AT.Resolucoes.Exe11;

// Estado: "Disponível", "Em Atendimento" ou "Reservado"
public record ResultadoDisponibilidade(string CodigoServico, string Nome, string Estado);
