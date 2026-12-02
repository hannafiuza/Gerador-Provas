namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>DTO de entrada da API.</summary>
public record GeracaoProvaDto(string Nome, string Disciplina, List<string> Conteudos, int NumeroQuestoes);
