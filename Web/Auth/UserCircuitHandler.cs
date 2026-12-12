using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Security.Claims;

namespace Web.Auth
{
    public class UserCircuitHandler : CircuitHandler
    {
        private readonly WebUserContext _currentUser;
        private readonly AuthenticationStateProvider _auth;

        public UserCircuitHandler(WebUserContext currentUser, AuthenticationStateProvider auth)
        {
            _currentUser = currentUser;
            _auth = auth;
        }

        public override async Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
        {
            var state = await _auth.GetAuthenticationStateAsync();
            string? id = state.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(id, out int userId))
            {
                _currentUser.Id = userId;
            }
        }
    }
}
