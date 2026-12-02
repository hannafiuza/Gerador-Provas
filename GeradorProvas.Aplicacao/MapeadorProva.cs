using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>Converte a prova persistida em ProvaDto; mantém ordem das questões e alternativas.</summary>
public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova) => new(
        prova.Id, prova.Nome, prova.Disciplina,
        prova.Questoes.Select((questao, indice) => new QuestaoProvaDto(
            indice + 1,
            questao.Enunciado,
            questao.Alternativas.Select((alternativa, posicao) =>
                new AlternativaDto((char)('A' + posicao), alternativa.Texto)).ToList()
        )).ToList());
}
