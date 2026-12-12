using Application.Auth;

namespace Web.Auth
{
    public class WebUserContext : ICurrentUser
    {
        public int Id { get; set; }
        public bool IsAuthorized => Id != 0;
    }
}
