using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>Abstração do sorteio, evitando acoplar o serviço ao Random.</summary>
public interface IEmbaralhador
{
    List<Questao> Embaralhar(IReadOnlyList<Questao> questoes);
}
