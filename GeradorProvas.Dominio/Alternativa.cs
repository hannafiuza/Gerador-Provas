namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

/// <summary>Uma alternativa na ordem original do cadastro.</summary>
public class Alternativa
{
    public string Texto { get; }
    public bool Correta { get; }

    public Alternativa(string texto, bool correta)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("O texto da alternativa é obrigatório.");
        Texto = texto;
        Correta = correta;
    }
}
