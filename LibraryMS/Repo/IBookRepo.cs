using LibraryMS.Models;

namespace LibraryMS.Repo
{
    public interface IBookRepo:IGenericRepo<Book>
    {
        public Task<IEnumerable<Book>> GetAvailableBooksAsync();
        public Task<IEnumerable<Book>> GetRelatedBooksAsync(int BookId);
        public Task UpdateByIdAsync(int BookId, Book book);

    }
}