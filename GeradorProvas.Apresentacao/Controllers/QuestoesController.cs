using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.Mvc;
namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao.Controllers;

/// <summary>Endpoints RF01, RF02 e RF03; regras ficam nos serviços.</summary>
[ApiController]
[Route("questoes")]
public class QuestoesController : ControllerBase
{
    private readonly ServicoCadastroQuestao _cadastro;
    private readonly ServicoConsultaQuestao _consulta;

    public QuestoesController(ServicoCadastroQuestao cadastro, ServicoConsultaQuestao consulta)
    {
        _cadastro = cadastro;
        _consulta = consulta;
    }

    [HttpPost]
    public IActionResult Cadastrar([FromBody] CadastroQuestaoDto dados)
    {
        try
        {
            var id = _cadastro.Cadastrar(dados);
            return CreatedAtAction(nameof(Obter), new { id }, new { id });
        }
        catch (ArgumentException erro) { return BadRequest(new { erro = erro.Message }); }
    }

    [HttpGet("{id:int}")]
    public IActionResult Obter(int id)
    {
        try { return Ok(_consulta.ObterPorId(id)); }
        catch (RecursoNaoEncontradoException erro) { return NotFound(new { erro = erro.Message }); }
    }

    [HttpGet]
    public IActionResult Listar([FromQuery] string? disciplina, [FromQuery] string? conteudo)
    {
        try { return Ok(_consulta.Listar(disciplina!, conteudo)); }
        catch (ArgumentException erro) { return BadRequest(new { erro = erro.Message }); }
    }
}
