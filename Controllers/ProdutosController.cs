
using Microsoft.AspNetCore.Mvc;
using CadastroProdutos.Models;
using CadastroProdutos.Services;

namespace CadastroProdutos.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutosController(ProdutoService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Adicionar([FromBody] Produto produto)
    {
        bool adicionado = _service.Adicionar(produto);

        if (!adicionado)
            return Conflict("Já existe um produto com esse código.");

        return CreatedAtAction(
            nameof(BuscarPorCodigo),
            new { codigo = produto.Codigo },
            produto
        );
    }

    [HttpGet("{codigo:int}")]
    public IActionResult BuscarPorCodigo(int codigo)
    {
        var produto = _service.BuscarPorCodigo(codigo);

        if (produto == null)
            return NotFound("Produto não encontrado.");

        return Ok(produto);
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_service.Listar());
    }

    [HttpPut("{codigo:int}")]
    public IActionResult Atualizar(int codigo, [FromBody] Produto produto)
    {
        bool atualizado = _service.Atualizar(codigo, produto);

        if (!atualizado)
            return NotFound("Produto não encontrado.");

        return Ok(produto);
    }

    [HttpDelete("{codigo:int}")]
    public IActionResult Excluir(int codigo)
    {
        bool excluido = _service.Excluir(codigo);

        if (!excluido)
            return NotFound("Produto não encontrado.");

        return NoContent();
    }
}

