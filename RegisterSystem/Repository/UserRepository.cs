using RegisterSystem.Models;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace RegisterSystem.Repository;

public class UserRepository : IUserRepository
{
    public void Add(User entity)
    {
        using UserContext db = new();
        db.Add(entity);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        using UserContext db = new();

        var userToRemove = db.Users.FirstOrDefault(u => u.UserId == id);

        if (userToRemove == null)
            return;

        db.Users.Remove(userToRemove);
        db.SaveChanges();
    }

    public List<User> GetAll()
    {
        using UserContext db = new();
        return db.Users.ToList();
    }

    public User GetById(int id)
    {
        using UserContext db = new();
        return db.Users.FirstOrDefault(u => u.UserId == id);
    }

    public void Update(User entity)
    {
        using UserContext db = new();
        db.Users.Update(entity);
        db.SaveChanges();
    }

    public User GetByUsername(string username)
    {
        using UserContext db = new();
        return db.Users.FirstOrDefault(u => u.Username == username);
    }

    public User Login(string username, string password)
    {
        using UserContext db = new();
        return db.Users.FirstOrDefault(u =>
        u.Username == username &&
        u.Password == password);
    }
}
