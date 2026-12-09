using System.Collections.Generic;
using ExoApi.Models;

namespace ExoApi.Repositories
{
    public interface ILivroRepository
    {
        IEnumerable<Livro> Listar();
        Livro BuscarPorId(int id);
        int Criar(Livro livro);
        bool Atualizar(int id, Livro livro);
        bool Excluir(int id);
    }
}
