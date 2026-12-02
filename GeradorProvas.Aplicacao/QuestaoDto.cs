namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>DTO de saída da API.</summary>
public record QuestaoDto(int Id, string Disciplina, string Conteudo, string Enunciado, List<AlternativaDto> Alternativas, char LetraCorreta);
