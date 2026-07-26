using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    [Authorize]

    public class ProductController : ControllerBase

    {

        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)

        {

            _context = context;

        }

        [HttpGet]

        public async Task<ActionResult<List<Product>>> GetProducts()

        {

            return await _context.Products.ToListAsync();

        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Product>> GetProduct(int id)

        {

            var product = await _context.Products.FindAsync(id);

            if (product == null)

            {

                return NotFound();

            }

            return product;

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<Product>> AddProduct(Product product)

        {

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(

                nameof(GetProduct),

                new { id = product.Id },

                product

            );

        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)

        {

            var oldProduct = await _context.Products.FindAsync(id);

            if (oldProduct == null)

            {

                return NotFound();

            }

            oldProduct.Name = product.Name;
            oldProduct.Price = product.Price;
            oldProduct.Quantity = product.Quantity;
            await _context.SaveChangesAsync();
            return NoContent();

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)

        {

            var product = await _context.Products.FindAsync(id);

            if (product == null)

            {

                return NotFound();

            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();

        }

    }

}