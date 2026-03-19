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
    public class AuthorService(NtierDbContext ntierDbContext)
    {
        public async Task<List<Author>> GetAllAuthors()
        {
            return await ntierDbContext.Authors
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Author>> GetAllAuthorsSearch(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Search value cannot be empty", nameof(value));

            return await ntierDbContext.Authors
                .AsNoTracking()
                .Where(d => d.Name.Contains(value) 
                    || d.Email.Contains(value) 
                    || d.Books.Any(b => b.Title.Contains(value)))
                .ToListAsync();
        }

        public async Task<Author> CreateAuthor(Author Author)
        {
            if (Author == null)
                throw new ArgumentException(nameof(Author), "Author name cannot be empty");
            if (await ntierDbContext.Authors.AnyAsync(d => d.Name.ToLower() == Author.Name.ToLower()))
                throw new ArgumentException("This name already exists", nameof(Author));

            if (Author == null)
                throw new ArgumentException(nameof(Author), "Author email cannot be empty");
            if (await ntierDbContext.Authors.AnyAsync(d => d.Email.ToLower() == Author.Email.ToLower()))
                throw new ArgumentException("This email already exists", nameof(Author));

            ntierDbContext.Authors.Add(Author);
            await ntierDbContext.SaveChangesAsync();
            return Author;
        }

        public async Task<Author> UpdateAuthor(Guid id, Author Author)
        {
            if (Author == null)
                throw new ArgumentException(nameof(Author), "Author cannot be null");

            var existingAuthor = await ntierDbContext.Authors.FirstOrDefaultAsync(d => d.Id == id);
            if (existingAuthor == null)
                throw new ArgumentException("Author not found", nameof(id));

            if (await ntierDbContext.Authors.AnyAsync(d => d.Name.ToLower() == Author.Name.ToLower() && d.Id != id))
                throw new ArgumentException("This name already exists", nameof(Author));
            if (await ntierDbContext.Authors.AnyAsync(d => d.Email.ToLower() == Author.Email.ToLower() && d.Id != id))
                throw new ArgumentException("This email already exists", nameof(Author));
           
            existingAuthor.Name = Author.Name;
            existingAuthor.Email = Author.Email;
            existingAuthor.ModifiedDate = DateTime.Now;

            await ntierDbContext.SaveChangesAsync();
            return existingAuthor;
        }

        public async Task DeleteAuthor(Guid id)
        {
            var Author = await ntierDbContext.Authors.FirstOrDefaultAsync(d => d.Id == id);
            if (Author == null)
                throw new Exception("Author with this id not found");
            ntierDbContext.Authors.Remove(Author);
            await ntierDbContext.SaveChangesAsync();
        }
    }
}
