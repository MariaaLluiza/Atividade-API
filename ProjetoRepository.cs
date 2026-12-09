using ExoApi.Data;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Repositories;

public class ProjetoRepository(AppDbContext context) : IProjetoRepository
{
    public Task<List<Projeto>> ListarPorUsuarioAsync(int usuarioId) =>
        context.Projetos.AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.CriadoEm)
            .ToListAsync();

    public Task<Projeto?> ObterPorIdAsync(int id, int usuarioId) =>
        context.Projetos.FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId);

    public async Task<Projeto> CriarAsync(Projeto projeto)
    {
        context.Projetos.Add(projeto);
        await context.SaveChangesAsync();
        return projeto;
    }

    public async Task AtualizarAsync(Projeto projeto)
    {
        await context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Projeto projeto)
    {
        context.Projetos.Remove(projeto);
        await context.SaveChangesAsync();
    }
}
