namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>DTO de entrada da API.</summary>
public record CadastroQuestaoDto(string Disciplina, string Conteudo, string Enunciado, List<AlternativaCadastroDto> Alternativas);
