using System;
using BusinessEntities;
using Common;
using Core.Factories;
using Data.Repositories;

namespace Core.Services.Users
{
    [AutoRegister]
    public class DeleteUserService : IDeleteUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdObjectFactory<User> _userFactory;

        public DeleteUserService(IUserRepository userRepository, IIdObjectFactory<User> userFactory)
        {
            _userRepository = userRepository;
            _userFactory = userFactory;
        }

        public void Delete(Guid id)
        {
            _userFactory.Delete(id);
        }
        public void Delete(User user)
        {
            _userRepository.Delete(user);
        }

        public void DeleteAll()
        {
            _userRepository.DeleteAll();
        }
    }
}