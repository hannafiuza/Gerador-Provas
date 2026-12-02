namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

/// <summary>RF05: consulta prova já gerada sem realizar outro sorteio.</summary>
public class ServicoConsultaProva
{
    private readonly IRepositorioProvas _repositorio;
    public ServicoConsultaProva(IRepositorioProvas repositorio) => _repositorio = repositorio;

    public ProvaDto ObterPorId(int id)
    {
        var prova = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Prova {id} não encontrada.");
        return MapeadorProva.ParaDto(prova);
    }
}
