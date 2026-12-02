namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

/// <summary>Prova gerada, mantendo as questões na ordem do sorteio (RN03).</summary>
public class Prova
{
    private readonly List<Questao> _questoes;
    public int Id { get; }
    public string Nome { get; }
    public string Disciplina { get; }
    public IReadOnlyList<Questao> Questoes => _questoes.AsReadOnly();

    public Prova(int id, string nome, string disciplina, IEnumerable<Questao> questoes)
    {
        if (id <= 0) throw new ArgumentException("O ID da prova deve ser positivo.");
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome da prova é obrigatório.");
        if (string.IsNullOrWhiteSpace(disciplina)) throw new ArgumentException("Disciplina é obrigatória.");
        _questoes = questoes?.ToList() ?? throw new ArgumentException("Questões são obrigatórias.");
        if (_questoes.Count == 0) throw new ArgumentException("A prova deve ter pelo menos uma questão.");
        if (_questoes.Any(q => q is null)) throw new ArgumentException("Questões não podem ser nulas.");
        if (_questoes.Select(q => q.Id).Distinct().Count() != _questoes.Count)
            throw new ArgumentException("Não é permitido repetir questões na mesma prova.");
        Id = id;
        Nome = nome;
        Disciplina = disciplina;
    }
}
