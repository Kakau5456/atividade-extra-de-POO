using LocadoraApi.Models;
using LocadoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoRepository _repository;

    public VeiculosController(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    // GET: /api/Veiculos
    [HttpGet]
    public IActionResult Listar()
    {
        var resultado = _repository.ObterTodos().Select(veiculo => new
        {
            id = veiculo.Id,
            tipo = veiculo.GetType().Name,
            placa = veiculo.Placa,
            modelo = veiculo.Modelo,
            anofabricacao = veiculo.AnoFabricacao,
            descricao = veiculo.Descricao(),
            diaria = veiculo.CalcularDiaria()
        });

        return Ok(resultado);
    }

    // POST: /api/Veiculos/carro
    [HttpPost("carro")]
    public IActionResult CadastrarCarro([FromBody] Carro carro)
    {
        if (string.IsNullOrWhiteSpace(carro.Placa))
        {
            return BadRequest(new { mensagem = "A placa é obrigatória." });
        }

        if (string.IsNullOrWhiteSpace(carro.Modelo))
        {
            return BadRequest(new { mensagem = "O modelo é obrigatório." });
        }

        int anoAtual = DateTime.Today.Year;
        if (carro.AnoFabricacao < 1900 || carro.AnoFabricacao > anoAtual + 1)
        {
            return BadRequest(new
            {
                mensagem = $"O ano de fabricação deve estar entre 1900 e {anoAtual + 1}."
            });
        }

        if (carro.NumeroPortas < 2 || carro.NumeroPortas > 5)
        {
            return BadRequest(new { mensagem = "O número de portas deve estar entre 2 e 5." });
        }

        _repository.Adicionar(carro);

        return CreatedAtAction(nameof(Listar), carro);
    }

    // GET: /api/Veiculos/{id}/valor
    [HttpGet("{id}/valor")]
    public IActionResult ObterValor(int id)
    {
        Veiculo? veiculo = _repository.ObterPorId(id);

        if (veiculo is null)
        {
            return NotFound(new { mensagem = "Veículo não encontrado." });
        }

        DateTime hoje = DateTime.Today;
        decimal diaria = veiculo.CalcularDiaria();

        int diasLocados = 0;
        if (veiculo.DataLocacao.HasValue)
        {
            diasLocados = Math.Max(
                0,
                (hoje - veiculo.DataLocacao.Value.Date).Days
            );
        }

        DateTime? dataDevolucaoPrevista =
            veiculo.DataLocacao?.AddDays(Veiculo.PrazoLocacaoDias);

        decimal valorTotal = diasLocados * diaria;

        return Ok(new
        {
            id = veiculo.Id,
            placa = veiculo.Placa,
            dataLocacao = veiculo.DataLocacao,
            dataDevolucaoPrevista,
            diaria,
            diasLocados,
            valorTotal
        });
    }
}
