using System;
using System.Collections.Generic;
using System.Text;

namespace Application.User
{
    public record UserDto(int user_id, string username, bool is_admin);
}
