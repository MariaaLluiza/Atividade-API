using System.Collections.Generic;
using ExoApi.Models;
using ExoApi.Repositories;

namespace ExoApi.Services
{
    public class LivroService
    {
        private readonly ILivroRepository _repository;
        public LivroService(ILivroRepository repository) { _repository = repository; }

        public IEnumerable<Livro> Listar() => _repository.Listar();
        public Livro BuscarPorId(int id) => _repository.BuscarPorId(id);
        public int Criar(Livro livro)
        {
            Validar(livro);
            return _repository.Criar(livro);
        }
        public bool Atualizar(int id, Livro livro)
        {
            Validar(livro);
            return _repository.Atualizar(id, livro);
        }
        public bool Excluir(int id) => _repository.Excluir(id);

        private void Validar(Livro livro)
        {
            if (livro == null || string.IsNullOrWhiteSpace(livro.Titulo))
                throw new System.ArgumentException("O título do livro é obrigatório.");
            if (livro.QuantidadePaginas.HasValue && livro.QuantidadePaginas.Value < 1)
                throw new System.ArgumentException("A quantidade de páginas deve ser maior que zero.");
        }
    }
}
