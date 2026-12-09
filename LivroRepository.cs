using System.Collections.Generic;
using ExoApi.Data;
using ExoApi.Models;
using MySql.Data.MySqlClient;

namespace ExoApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly MySqlConnectionFactory _factory;
        public LivroRepository(MySqlConnectionFactory factory) { _factory = factory; }

        public IEnumerable<Livro> Listar()
        {
            var lista = new List<Livro>();
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros ORDER BY Id", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) lista.Add(Mapear(reader));
                }
            }
            return lista;
        }

        public Livro BuscarPorId(int id)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros WHERE Id=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                        return reader.Read() ? Mapear(reader) : null;
                }
            }
        }

        public int Criar(Livro livro)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel) VALUES (@titulo, @paginas, @disponivel); SELECT LAST_INSERT_ID();", con))
                {
                    cmd.Parameters.AddWithValue("@titulo", livro.Titulo);
                    cmd.Parameters.AddWithValue("@paginas", (object)livro.QuantidadePaginas ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@disponivel", livro.Disponivel);
                    return System.Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Atualizar(int id, Livro livro)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "UPDATE Livros SET Titulo=@titulo, QuantidadePaginas=@paginas, Disponivel=@disponivel WHERE Id=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@titulo", livro.Titulo);
                    cmd.Parameters.AddWithValue("@paginas", (object)livro.QuantidadePaginas ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@disponivel", livro.Disponivel);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Excluir(int id)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand("DELETE FROM Livros WHERE Id=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Livro Mapear(MySqlDataReader reader)
        {
            return new Livro
            {
                Id = reader.GetInt32("Id"),
                Titulo = reader.GetString("Titulo"),
                QuantidadePaginas = reader.IsDBNull(reader.GetOrdinal("QuantidadePaginas"))
                    ? (int?)null : reader.GetInt32("QuantidadePaginas"),
                Disponivel = reader.GetBoolean("Disponivel")
            };
        }
    }
}
