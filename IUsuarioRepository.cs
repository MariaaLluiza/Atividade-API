namespace ExoApi.Repositories
{
    public interface IUsuarioRepository
    {
        int Criar(string email, string senhaHash);
        string BuscarSenhaPorEmail(string email);
        void AtualizarSenha(string email, string senhaHash);
        bool EmailExiste(string email);
    }
}
