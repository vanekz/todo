using Application.Auth;
using System.Security.Claims;

namespace Api.Auth
{
    public class ApiUserContext : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public ApiUserContext(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public int Id
        {
            get
            {
                string? id = _accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return int.TryParse(id, out int userId) ? userId : 0;
            }
            
        }

        public bool IsAuthorized => Id != 0;
    }
}
