namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>RF02 e RF03: consulta questões sem alterar o repositório.</summary>
public class ServicoConsultaQuestao
{
    private readonly IRepositorioQuestoes _repositorio;
    public ServicoConsultaQuestao(IRepositorioQuestoes repositorio) => _repositorio = repositorio;

    public QuestaoDto ObterPorId(int id)
    {
        var questao = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Questão {id} não encontrada.");
        return MapeadorQuestao.ParaDto(questao);
    }

    public List<QuestaoDto> Listar(string disciplina, string? conteudo)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
            throw new ArgumentException("Disciplina é obrigatória.");
        return _repositorio.Listar(disciplina, conteudo)
            .Select(MapeadorQuestao.ParaDto).ToList();
    }
}
