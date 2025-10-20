using LibraryMS.DTOs;
using LibraryMS.Models;
using LibraryMS.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        readonly IBookRepo _bookRepo;
        readonly IGenericRepo<Genre> _genre;
        readonly IGenericRepo<Author> _author;

        public BookController(IBookRepo bookRepo, IGenericRepo<Genre> genre, IGenericRepo<Author> author)
        {
            _bookRepo = bookRepo;
            _genre = genre;
            _author = author;
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(CreateBookDTO b )
        {
            var genres = await _genre.GetByIdAsync(b.GenreId);
            var authors = await _author.GetAllAsync();
            var bookauthors = authors.Where(c=> b.AuthorsIds.Contains(c.Id)).ToList();

            if(!bookauthors.Any()) return NotFound();
            if (genres == null) return BadRequest();
            var book = new Book
            {
                Title = b.Title,
                Description = b.Description,
                CopiesAvailable = b.CopiesAvailable,
                PublishedDate = b.PublishedDate,
                GenreId = b.GenreId,
                Authors = bookauthors
            };
            _bookRepo.AddAsync(book);
            return Created();
        }
        [HttpGet]
        public async Task<IActionResult> GetAvailableBooks()
        {
           var books= await _bookRepo.GetAvailableBooksAsync();

            if(books == null) return NotFound();

            var res = books.Where(c => c.CopiesAvailable > 0).OrderByDescending(p => p.PublishedDate).Select(x => new
            {
                title = x.Title,
                description = x.Description,
                copies = x.CopiesAvailable,
                publisheddate = x.PublishedDate,
                genre = x.genre.Name,
                authors = x.Authors.Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name,
                    Bio = c.Bio
                }).ToList()
            });
            return Ok(res);
        }

    }
}
