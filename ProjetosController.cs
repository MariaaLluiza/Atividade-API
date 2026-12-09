using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/projetos")]
[Authorize]
public class ProjetosController(IProjetoRepository projetos) : ControllerBase
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProjetoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var lista = await projetos.ListarPorUsuarioAsync(UsuarioId);
        return Ok(lista.Select(Mapear));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var projeto = await projetos.ObterPorIdAsync(id, UsuarioId);
        return projeto is null ? NotFound(new { mensagem = "Projeto não encontrado." }) : Ok(Mapear(projeto));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProjetoRespostaDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Criar(ProjetoCriacaoDto dto)
    {
        if (dto.DataInicio.HasValue && dto.DataFim.HasValue && dto.DataFim < dto.DataInicio)
            return BadRequest(new { mensagem = "A data final não pode ser anterior à data inicial." });

        var projeto = new Projeto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            Status = dto.Status,
            UsuarioId = UsuarioId
        };

        await projetos.CriarAsync(projeto);
        return CreatedAtAction(nameof(Obter), new { id = projeto.Id }, Mapear(projeto));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, ProjetoAtualizacaoDto dto)
    {
        if (dto.DataInicio.HasValue && dto.DataFim.HasValue && dto.DataFim < dto.DataInicio)
            return BadRequest(new { mensagem = "A data final não pode ser anterior à data inicial." });

        var projeto = await projetos.ObterPorIdAsync(id, UsuarioId);
        if (projeto is null)
            return NotFound(new { mensagem = "Projeto não encontrado." });

        projeto.Nome = dto.Nome.Trim();
        projeto.Descricao = dto.Descricao?.Trim();
        projeto.DataInicio = dto.DataInicio;
        projeto.DataFim = dto.DataFim;
        projeto.Status = dto.Status;

        await projetos.AtualizarAsync(projeto);
        return Ok(Mapear(projeto));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var projeto = await projetos.ObterPorIdAsync(id, UsuarioId);
        if (projeto is null)
            return NotFound(new { mensagem = "Projeto não encontrado." });

        await projetos.ExcluirAsync(projeto);
        return NoContent();
    }

    private static ProjetoRespostaDto Mapear(Projeto p) =>
        new(p.Id, p.Nome, p.Descricao, p.DataInicio, p.DataFim, p.Status, p.CriadoEm);
}
