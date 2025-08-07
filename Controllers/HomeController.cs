using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB2_AMBA.Models;

namespace PRELIM_LAB2_AMBA.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Create Book instance
            var book = new Book
            {
                Id = 1,
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald"
            };

            // Create Customer instance
            var customer = new Customer
            {
                FirstName = "Jane",
                LastName = "Doe",
                MiddleName = "A.",
                Title = "Ms.",
                Email = "jane.doe@example.com"
            };

            // Pass both to the view using ViewModel
            var viewModel = new HomeViewModel
            {
                Book = book,
                Customer = customer
            };

            return View(viewModel);
        }
    }
}
