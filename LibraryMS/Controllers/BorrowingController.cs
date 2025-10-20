using System.Diagnostics.CodeAnalysis;
using LibraryMS.DTOs;
using LibraryMS.Models;
using LibraryMS.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        readonly IGenericRepo<Borrowing> _Repo;

        public BorrowingController(IGenericRepo<Borrowing> Repo)
        {
            _Repo = Repo;
        }
     

    }
}
