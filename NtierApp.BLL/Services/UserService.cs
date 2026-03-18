using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NtierApp.Core.Models;
using NtierApp.DAL.Context;

namespace NtierApp.BLL.Services
{
	public class UserService(NtierDbContext ntierDbContext)
	{
		public async Task<List<User>> GetAllUsers()
		{
			return await ntierDbContext.Users
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<List<User>> GetAllUsersSearch(string value)
		{
			if (string.IsNullOrEmpty(value))
				throw new ArgumentException("Search value cannot be empty", nameof(value));

			return await ntierDbContext.Users
				.AsNoTracking()
				.Where(d => d.Name.Contains(value) || d.Email.Contains(value) || d.Password.Contains(value))
				.ToListAsync();
		}

		public async Task<User> CreateUser(User user)
		{
			if (user == null)
				throw new ArgumentException(nameof(user), "User name cannot be empty");
			if(await ntierDbContext.Users.AnyAsync(d => d.Name.ToLower()==user.Name.ToLower()))
				throw new ArgumentException("This name already exists", nameof(user));

			if (user == null)
				throw new ArgumentException(nameof(user), "User email cannot be empty");
			if (await ntierDbContext.Users.AnyAsync(d => d.Email.ToLower() == user.Email.ToLower()))
				throw new ArgumentException("This email already exists", nameof(user));

			if (user == null)
				throw new ArgumentException(nameof(user), "User password cannot be empty");
			if (await ntierDbContext.Users.AnyAsync(d => d.Password.ToLower() == user.Password.ToLower()))
				throw new ArgumentException("This password already exists", nameof(user));

			ntierDbContext.Users.Add(user);
			await ntierDbContext.SaveChangesAsync();
			return user;
		}


	}
}
