namespace Application.Auth
{
    public interface IAuthService
    {
        public Task<bool> AuthorizeUser(string username, string password);
        public Task<bool> LogoutUser();
    }
}
