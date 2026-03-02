using System;
using System.Collections.Generic;
using System.Text;

using RegisterSystem.Models;

namespace RegisterSystem.Repository;

public interface IUserRepository : IRepository<User>
{
    User GetByUsername(string username);
    User Login(string username, string password);
}
