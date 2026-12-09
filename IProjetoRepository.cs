using ExoApi.Models;

namespace ExoApi.Repositories;

public interface IProjetoRepository
{
    Task<List<Projeto>> ListarPorUsuarioAsync(int usuarioId);
    Task<Projeto?> ObterPorIdAsync(int id, int usuarioId);
    Task<Projeto> CriarAsync(Projeto projeto);
    Task AtualizarAsync(Projeto projeto);
    Task ExcluirAsync(Projeto projeto);
}
