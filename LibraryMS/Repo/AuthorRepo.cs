using LibraryMS.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Repo
{
    public class AuthorRepo : GenericRepo<Author>, IAuthorRepo
    {
        readonly AppDbContext _db;
        public AuthorRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<object> GetAllGroubedByYear()
        {
            var books = await _db.Books
                .GroupBy(x => x.PublishedDate.Year)
                .Select(x=> new 
                {
                    publishyear = x.Key,
                    BooksCount = x.Count()
            }).ToListAsync();
            return books;
        }

        public Task<bool> UpdateAuthor(Author author, int id)
        {
            throw new NotImplementedException();
        }
    }
}
