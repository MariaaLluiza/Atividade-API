using ExoApi.Data;
using MySql.Data.MySqlClient;

namespace ExoApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly MySqlConnectionFactory _factory;
        public UsuarioRepository(MySqlConnectionFactory factory) { _factory = factory; }

        public int Criar(string email, string senhaHash)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "INSERT INTO Usuarios (Email, Senha) VALUES (@email, @senha); SELECT LAST_INSERT_ID();", con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@senha", senhaHash);
                    return System.Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public string BuscarSenhaPorEmail(string email)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand("SELECT Senha FROM Usuarios WHERE Email=@email LIMIT 1", con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    var resultado = cmd.ExecuteScalar();
                    return resultado == null || resultado == System.DBNull.Value ? null : resultado.ToString();
                }
            }
        }

        public void AtualizarSenha(string email, string senhaHash)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand("UPDATE Usuarios SET Senha=@senha WHERE Email=@email", con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@senha", senhaHash);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool EmailExiste(string email)
        {
            using (var con = _factory.CreateConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM Usuarios WHERE Email=@email", con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}
