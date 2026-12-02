using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>Contrato para armazenar e consultar provas.</summary>
public interface IRepositorioProvas
{
    int ObterProximoId();
    void Adicionar(Prova prova);
    Prova? ObterPorId(int id);
}
