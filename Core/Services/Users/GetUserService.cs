using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;

namespace Core.Services.Users
{
    [AutoRegister]
    public class GetUserService : IGetUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly InMemoryUserRepository _inMemoryUserRepository;

        public GetUserService(IUserRepository userRepository, InMemoryUserRepository inMemoryUserRepository )
        {
            _userRepository = userRepository;
            _inMemoryUserRepository = inMemoryUserRepository;
        }

        public HttpResponseMessage GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public User GetUser(Guid id)
        {
            return _userRepository.Get(id);
        }

        public IEnumerable<User> GetUsers(UserTypes? userType = null, string name = null, string email = null)
        {
            // Assuming _userRepository.Get() returns all users
            var users = _userRepository.Get();

            if (userType.HasValue)
                users = users.Where(u => u.Type == userType.Value);

            if (!string.IsNullOrEmpty(name))
                users = users.Where(u => u.Name == name);

            if (!string.IsNullOrEmpty(email))
                users = users.Where(u => u.Email == email);

            return users;
        }
    }
}