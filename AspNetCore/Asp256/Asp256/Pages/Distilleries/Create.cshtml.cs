using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Asp256.Data;
using Asp256.Models.Whisky;

namespace Asp256.Pages.Distilleries
{
    public class CreateModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public CreateModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Distillery Distillery { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Distilleries.Add(Distillery);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}