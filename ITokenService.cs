using ExoApi.Models;

namespace ExoApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario);
}
