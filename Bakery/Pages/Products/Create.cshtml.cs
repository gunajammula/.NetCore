using Bakery.Data;
using Bakery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bakery.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly Bakery.Data.BakeryContext _context;
        private readonly IWebHostEnvironment _environment;

        [BindProperty,Display(Name="Product Image")]
        public IFormFile ProductImage { get; set; } 

        public CreateModel(Bakery.Data.BakeryContext context, IWebHostEnvironment environment)
        {
            _context = context;
            this._environment = environment;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Product.ImageName");

            if (!ModelState.IsValid || _context.Products == null || Product == null || ProductImage == null)
            {
                return Page();
            }

          
            string fileName = Path.GetFileName(ProductImage.FileName);
            Product.ImageName = fileName;

            
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder); // Safe to call if it already exists

           
            var imageFile = Path.Combine(uploadsFolder, fileName);

           
            using (var fileStream = new FileStream(imageFile, FileMode.Create))
            {
                await ProductImage.CopyToAsync(fileStream);
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
