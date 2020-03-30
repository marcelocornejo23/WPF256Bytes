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
    public class EditModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public EditModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Whisky Whisky { get; set; }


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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Whisky = await _context.Whisky.FirstOrDefaultAsync(m => m.ID == id);

            if (Whisky == null)
            {
                return NotFound();
            }
            PopulateDistilleriesDropDownList(_context);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Whisky).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WhiskyExists(Whisky.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool WhiskyExists(int id)
        {
            return _context.Whisky.Any(e => e.ID == id);
        }
    }
}
