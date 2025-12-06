using Microsoft.AspNetCore.Mvc;
using ThinkB.Invoice.Database;
using ThinkB.Invoice.Models;

namespace ThinkB.Invoice.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public InvoiceController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public IActionResult GetInvoice()
        {
            List<Item> items = _appDbContext.InvoiceItems.Select(i => new Item
            {
                name = i.Name,
                price = i.Price
            }).ToList();
            
            if (items.Count > 0) // NullReferenceException
            {
                return Ok(new { items });
            }

            return NotFound("No invoice found");
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}
