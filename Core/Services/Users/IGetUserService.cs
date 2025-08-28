using System;
using System.Collections.Generic;
using System.Net.Http;
using BusinessEntities;

namespace Core.Services.Users
{
    public interface IGetUserService
    {
        User GetUser(Guid id);
        HttpResponseMessage GetAllUsers();

        IEnumerable<User> GetUsers(UserTypes? userType = null, string name = null, string email = null);
    }
}