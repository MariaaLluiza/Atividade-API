using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace ExoApi.Data
{
    public class MySqlConnectionFactory
    {
        private readonly string _connectionString;
        public MySqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySql");
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
