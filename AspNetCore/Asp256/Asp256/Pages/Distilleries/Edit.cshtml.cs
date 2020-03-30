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

namespace Asp256.Pages.Distilleries
{
    public class EditModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public EditModel(Asp256.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Distillery Distillery { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Distillery = await _context.Distilleries.FirstOrDefaultAsync(m => m.DistilleryID == id);

            if (Distillery == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Distillery).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DistilleryExists(Distillery.DistilleryID))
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

        private bool DistilleryExists(int id)
        {
            return _context.Distilleries.Any(e => e.DistilleryID == id);
        }
    }
}
