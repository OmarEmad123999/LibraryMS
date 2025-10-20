using LibraryMS.Models;

namespace LibraryMS.Repo
{
    public interface IAuthorRepo : IGenericRepo<Author>
    {
        public Task<object> GetAllGroubedByYear();
        public Task<bool> UpdateAuthor(Author author, int id);
    }
}
