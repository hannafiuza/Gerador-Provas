using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>Conversão de Questao para DTO de consulta (RF02 e RF03).</summary>
public static class MapeadorQuestao
{
    public static QuestaoDto ParaDto(Questao questao) => new(
        questao.Id, questao.Disciplina, questao.Conteudo, questao.Enunciado,
        questao.Alternativas.Select((alternativa, indice) =>
            new AlternativaDto((char)('A' + indice), alternativa.Texto)).ToList(),
        (char)('A' + questao.Alternativas.ToList().FindIndex(a => a.Correta)));
}
