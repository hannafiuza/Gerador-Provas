using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao.Controllers;

/// <summary>Endpoints RF04 e RF05; apenas traduz resultados/exceções para HTTP.</summary>
[ApiController]
[Route("provas")]
public class ProvasController : ControllerBase
{
    private readonly ServicoGeradorProva _gerador;
    private readonly ServicoConsultaProva _consulta;

    public ProvasController(ServicoGeradorProva gerador, ServicoConsultaProva consulta)
    {
        _gerador = gerador;
        _consulta = consulta;
    }

    [HttpPost]
    public IActionResult Gerar([FromBody] GeracaoProvaDto dados)
    {
        try
        {
            var prova = _gerador.GerarProva(dados);
            return CreatedAtAction(nameof(Obter), new { id = prova.Id }, prova);
        }
        catch (ArgumentException erro) { return BadRequest(new { erro = erro.Message }); }
        catch (RegraNegocioException erro) { return UnprocessableEntity(new { erro = erro.Message }); }
    }

    [HttpGet("{id:int}")]
    public IActionResult Obter(int id)
    {
        try { return Ok(_consulta.ObterPorId(id)); }
        catch (RecursoNaoEncontradoException erro) { return NotFound(new { erro = erro.Message }); }
    }
}
