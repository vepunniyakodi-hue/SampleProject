// Data/Repositories/InMemoryUserRepository.cs
using BusinessEntities;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

public class InMemoryUserRepository : IUserRepository, IRepository<User>
{
    private static List<User> _users = new List<User>();
    //public InMemoryUserRepository(IEnumerable<User> initialUsers)
    //{
    //    _users = initialUsers?.ToList() ?? new List<User>();
    //}

    // Implementation of IUserRepository.Get
    public IEnumerable<User> Get(string username = null, string email = null, string userType = null)
    {
        return _users.Where(user =>
            (string.IsNullOrEmpty(username) || user.Username == username) &&
            (string.IsNullOrEmpty(email) || user.Email == email) &&
            (string.IsNullOrEmpty(userType) || user.UserType == userType));
    }

    // Implementation of IUserRepository.DeleteAll
    public void DeleteAll()
    {
        _users.Clear();
    }

    // Implementation of IRepository<User>.Save
    public void Save(User entity)
    {
        var existingUser = _users.FirstOrDefault(user => user.Id == entity.Id);
        if (existingUser != null)
        {
            _users.Remove(existingUser);
        }
        _users.Add(entity);
    }

    // Implementation of IRepository<User>.Delete
    public void Delete(User entity)
    {
        _users.Remove(entity);
    }

    // Implementation of IRepository<User>.Get
    public User Get(Guid id)
    {
        return _users.FirstOrDefault(user => user.Id == id);
    }

    public IEnumerable<User> Get(UserTypes? userType = null, string name = null, string email = null)
    {
        return _users.Where(user =>
            (!userType.HasValue || user.Type == userType.Value) &&
            (string.IsNullOrEmpty(name) || user.Name == name) &&
            (string.IsNullOrEmpty(email) || user.Email == email));
    }
}
