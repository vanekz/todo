using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Auth
{
    public class UserContext : ICurrentUser
    {
        public int Id { get; set; }
        public bool isAuthorized;

        bool ICurrentUser.IsAuthorized => isAuthorized;
    }
}
