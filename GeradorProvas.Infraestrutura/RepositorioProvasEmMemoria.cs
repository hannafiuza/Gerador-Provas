using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

/// <summary>Guarda as provas, preservando a ordem do sorteio para futuras consultas.</summary>
public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = new();
    private readonly object _sincronizacao = new();
    private int _ultimoId;

    public int ObterProximoId() => Interlocked.Increment(ref _ultimoId);
    public void Adicionar(Prova prova)
    {
        lock (_sincronizacao) { _provas.Add(prova); }
    }
    public Prova? ObterPorId(int id)
    {
        lock (_sincronizacao) { return _provas.FirstOrDefault(p => p.Id == id); }
    }
}
