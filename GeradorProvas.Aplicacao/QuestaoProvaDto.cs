namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>DTO de saída da API.</summary>
public record QuestaoProvaDto(int Numero, string Enunciado, List<AlternativaDto> Alternativas);
