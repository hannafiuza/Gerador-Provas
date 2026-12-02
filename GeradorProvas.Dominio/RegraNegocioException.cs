namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

/// <summary>Indica uma regra de negócio que impede a geração da prova.</summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
