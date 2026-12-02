using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

/// <summary>Aplica Fisher-Yates para embaralhar sem duplicar questões.</summary>
public class EmbaralhadorAleatorio : IEmbaralhador
{
    private readonly Random _random;
    public EmbaralhadorAleatorio(Random random) => _random = random;

    public List<Questao> Embaralhar(IReadOnlyList<Questao> questoes)
    {
        var resultado = questoes.ToList();
        for (int i = resultado.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (resultado[i], resultado[j]) = (resultado[j], resultado[i]);
        }
        return resultado;
    }
}
