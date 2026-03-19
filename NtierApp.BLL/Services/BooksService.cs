using Microsoft.EntityFrameworkCore;
using NtierApp.Core.Models;
using NtierApp.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NtierApp.BLL.Services
{
    public class BooksService(NtierDbContext ntierDbContext)
    {
        public async Task<List<Books>> GetAllBooks()
        {
            return await ntierDbContext.Book
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Books>> GetAllBooksSearch(string search)
        {
            if (string.IsNullOrEmpty(search))
                throw new ArgumentException("Search value cannot be empty", nameof(search));
            return await ntierDbContext.Book
                .Where(b => b.Title.Contains(search)
                    || (b.Description != null && b.Description.Contains(search)))
                .ToListAsync();
        }

        public async Task<Books> CreateBook(Books Books)
        {
            if (Books == null)
                throw new ArgumentException(nameof(Author), "Books title cannot be empty");
            if (await ntierDbContext.Book.AnyAsync(b => b.Title.ToLower() == Books.Title.ToLower()))
                throw new ArgumentException("This name already exists", nameof(Core.Models.Books));

            if (Books == null)
                throw new ArgumentException(nameof(Author), "Books description cannot be empty");
            if (await ntierDbContext.Book.AnyAsync(b => b.Description != null && b.Description.ToLower() == Books.Description.ToLower()))
                throw new ArgumentException("This description already exists", nameof(Core.Models.Books));

            
            await ntierDbContext.Book.AddAsync(Books);
            await ntierDbContext.SaveChangesAsync();
            return Books;
        }

        public async Task<Books> UpdateBook(Guid id, Books Books)
        {
            if (Books == null)
                throw new ArgumentException(nameof(Books), "Book cannot be null");

            var existingBook = await ntierDbContext.Authors.FirstOrDefaultAsync(b => b.Id == id);
            if (existingBook == null)
                throw new ArgumentException("Book not found", nameof(id));
        }
    }

    
}
