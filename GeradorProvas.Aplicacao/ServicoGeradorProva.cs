using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>RF04: filtra, sorteia sem repetição, cria, guarda e devolve a prova.</summary>
public class ServicoGeradorProva
{
    private readonly IRepositorioQuestoes _repositorioQuestoes;
    private readonly IRepositorioProvas _repositorioProvas;
    private readonly IEmbaralhador _embaralhador;

    public ServicoGeradorProva(IRepositorioQuestoes repositorioQuestoes,
        IRepositorioProvas repositorioProvas, IEmbaralhador embaralhador)
    {
        _repositorioQuestoes = repositorioQuestoes;
        _repositorioProvas = repositorioProvas;
        _embaralhador = embaralhador;
    }

    public ProvaDto GerarProva(GeracaoProvaDto dados)
    {
        if (dados is null) throw new ArgumentException("Dados da prova são obrigatórios.");
        if (string.IsNullOrWhiteSpace(dados.Nome)) throw new ArgumentException("Nome é obrigatório.");
        if (string.IsNullOrWhiteSpace(dados.Disciplina)) throw new ArgumentException("Disciplina é obrigatória.");
        if (dados.Conteudos is null || dados.Conteudos.Count == 0 ||
            dados.Conteudos.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Informe ao menos um conteúdo válido.");
        if (dados.NumeroQuestoes <= 0) throw new ArgumentException("Número de questões deve ser positivo.");

        var disponiveis = _repositorioQuestoes.Filtrar(dados.Disciplina, dados.Conteudos);
        if (disponiveis.Count < dados.NumeroQuestoes)
            throw new RegraNegocioException(
                $"Questões insuficientes: existem {disponiveis.Count} disponíveis e foram solicitadas {dados.NumeroQuestoes}.");

        // Embaralha toda a lista filtrada e toma as primeiras N, sem repetição (RN03).
        var sorteadas = _embaralhador.Embaralhar(disponiveis).Take(dados.NumeroQuestoes);
        var prova = new Prova(_repositorioProvas.ObterProximoId(),
            dados.Nome, dados.Disciplina, sorteadas);
        _repositorioProvas.Adicionar(prova);
        return MapeadorProva.ParaDto(prova);
    }
}
