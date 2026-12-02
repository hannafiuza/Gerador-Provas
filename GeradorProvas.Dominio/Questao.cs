namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

/// <summary>Entidade de questão; valida a regra RN01 na construção.</summary>
public class Questao
{
    private readonly List<Alternativa> _alternativas;
    public int Id { get; }
    public string Disciplina { get; }
    public string Conteudo { get; }
    public string Enunciado { get; }
    public IReadOnlyList<Alternativa> Alternativas => _alternativas.AsReadOnly();

    public Questao(int id, string disciplina, string conteudo, string enunciado, IEnumerable<Alternativa> alternativas)
    {
        if (id <= 0) throw new ArgumentException("O ID da questão deve ser positivo.");
        if (string.IsNullOrWhiteSpace(disciplina)) throw new ArgumentException("Disciplina é obrigatória.");
        if (string.IsNullOrWhiteSpace(conteudo)) throw new ArgumentException("Conteúdo é obrigatório.");
        if (string.IsNullOrWhiteSpace(enunciado)) throw new ArgumentException("Enunciado é obrigatório.");
        _alternativas = alternativas?.ToList() ?? throw new ArgumentException("Alternativas são obrigatórias.");
        if (_alternativas.Count < 2 || _alternativas.Count > 5)
            throw new ArgumentException("Uma questão deve ter de 2 a 5 alternativas.");
        if (_alternativas.Any(a => a is null))
            throw new ArgumentException("Alternativas não podem ser nulas.");
        if (_alternativas.Count(a => a.Correta) != 1)
            throw new ArgumentException("Exatamente uma alternativa deve estar correta.");
        Id = id;
        Disciplina = disciplina;
        Conteudo = conteudo;
        Enunciado = enunciado;
    }
}
