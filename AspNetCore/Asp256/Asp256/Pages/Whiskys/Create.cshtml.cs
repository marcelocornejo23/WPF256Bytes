using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Asp256.Data;
using Asp256.Models.Whisky;

namespace Asp256.Pages.Whiskys
{
    public class CreateModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public CreateModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public SelectList Distilleries { get; set; }

        public void PopulateDistilleriesDropDownList(ApplicationDbContext _context,
            object selectedDistillery = null)
        {
            var distilleriesQuery = from d in _context.Distilleries
                                    orderby d.Name // Sort by name.
                                    select d;

            Distilleries = new SelectList(distilleriesQuery.AsNoTracking(),
                        "DistilleryID", "Name", selectedDistillery);
        }
        public IActionResult OnGet()
        {
            PopulateDistilleriesDropDownList(_context);
            return Page();
        }

        [BindProperty]
        public Whisky Whisky { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Whisky.Add(Whisky);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}