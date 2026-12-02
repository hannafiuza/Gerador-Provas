namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>DTO de saída da API.</summary>
public record ProvaDto(int Id, string Nome, string Disciplina, List<QuestaoProvaDto> Questoes);
