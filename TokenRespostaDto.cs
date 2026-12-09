namespace ExoApi.DTOs;

public record TokenRespostaDto(string Token, DateTime ExpiraEm, UsuarioRespostaDto Usuario);
