using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

/// <summary>Guarda questões em memória enquanto o processo estiver em execução.</summary>
public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = new();
    private readonly object _sincronizacao = new();
    private int _ultimoId;

    public int ObterProximoId() => Interlocked.Increment(ref _ultimoId);
    public void Adicionar(Questao questao)
    {
        lock (_sincronizacao) { _questoes.Add(questao); }
    }
    public Questao? ObterPorId(int id)
    {
        lock (_sincronizacao) { return _questoes.FirstOrDefault(q => q.Id == id); }
    }
    public IReadOnlyList<Questao> Listar(string disciplina, string? conteudo)
    {
        lock (_sincronizacao)
        {
            return _questoes.Where(q =>
                q.Disciplina == disciplina && (conteudo is null || q.Conteudo == conteudo)).ToList();
        }
    }
    public IReadOnlyList<Questao> Filtrar(string disciplina, IReadOnlyList<string> conteudos)
    {
        lock (_sincronizacao)
        {
            return _questoes.Where(q => q.Disciplina == disciplina &&
                conteudos.Contains(q.Conteudo)).ToList();
        }
    }
}
