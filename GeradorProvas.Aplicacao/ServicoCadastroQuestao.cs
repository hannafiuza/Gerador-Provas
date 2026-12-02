using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>RF01: valida e cadastra uma questão por vez (SRP).</summary>
public class ServicoCadastroQuestao
{
    private readonly IRepositorioQuestoes _repositorio;
    public ServicoCadastroQuestao(IRepositorioQuestoes repositorio) => _repositorio = repositorio;

    public int Cadastrar(CadastroQuestaoDto dados)
    {
        if (dados is null) throw new ArgumentException("Dados da questão são obrigatórios.");
        var alternativas = dados.Alternativas?.Select(a =>
            a is null ? throw new ArgumentException("Alternativa inválida.") :
            new Alternativa(a.Texto, a.Correta)).ToList();
        // Valida antes de consumir o próximo ID; cadastros inválidos não criam lacunas.
        _ = new Questao(1, dados.Disciplina, dados.Conteudo, dados.Enunciado, alternativas!);
        var questao = new Questao(_repositorio.ObterProximoId(), dados.Disciplina,
            dados.Conteudo, dados.Enunciado, alternativas!);
        _repositorio.Adicionar(questao);
        return questao.Id;
    }
}
