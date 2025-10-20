using System.Net;
using LibraryMS.DTOs;
using LibraryMS.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Repo
{
    public class BookRepo : GenericRepo<Book>, IBookRepo
    {
        readonly AppDbContext _db;

        public BookRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            return await _db.Books.Include(c => c.Authors).Include(p => p.genre).ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetRelatedBooksAsync(int BookId)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateByIdAsync(int BookId, Book book)
        {
            var exist = await _db.Books
                .Include(b => b.Authors)
                .FirstOrDefaultAsync(b => b.Id == BookId);


            exist.Title = book.Title;
            exist.Description = book.Description;
            exist.CopiesAvailable = book.CopiesAvailable;
            exist.PublishedDate = book.PublishedDate;
            exist.GenreId = book.GenreId;
            exist.Authors = book.Authors;

            _db.Books.Update(exist);
            await _db.SaveChangesAsync();
           
        }

    }
}


