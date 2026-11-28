using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Data;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Controllers
{
    [Route("Movie")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MovieController(ApplicationDbContext db) => _db = db;

        private static readonly List<Customer> customers = new()
        {
            new Customer { Id = 1, Name = "Customer 1" },
            new Customer { Id = 2, Name = "Customer 2" },
            new Customer { Id = 3, Name = "Customer 3" },
        };

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
            => View(await _db.Movies.AsNoTracking().ToListAsync());

        [Route("List")]
        public async Task<IActionResult> List()
            => View(await _db.Movies.AsNoTracking().ToListAsync());

        [Route("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            return Content("Test Id" + id);
        }

        [Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int? month, int year)
        {
            if (month == null)
            {
                return Content($"Films sortis en {year}");
            }
            return Content($"Films sortis en {month}/{year}");
        }

        [Route("Customers")]
        public IActionResult Customers()
        {
            var viewModel = new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = customers
            };
            return View(viewModel);
        }

        [Route("CustomerDetails/{id:int}")]
        public IActionResult CustomerDetails(int id)
        {
            var customer = customers.FirstOrDefault(c => c.Id == id);

            if (customer == null)
            {
                return Content("Client introuvable");
            }
            return Content($"Client : {customer.Name}");
        }
    }
}