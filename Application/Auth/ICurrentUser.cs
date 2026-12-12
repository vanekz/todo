namespace Application.Auth
{
    public interface ICurrentUser
    {
        int Id { get; }
        bool IsAuthorized { get; }
    }
}
