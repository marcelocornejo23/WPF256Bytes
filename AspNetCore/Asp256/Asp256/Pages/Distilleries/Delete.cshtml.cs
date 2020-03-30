using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Asp256.Data;
using Asp256.Models.Whisky;

namespace Asp256.Pages.Distilleries
{
    public class DeleteModel : PageModel
    {
        private readonly Asp256.Data.ApplicationDbContext _context;

        public DeleteModel(Asp256.Data.ApplicationDbContext context)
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Distillery = await _context.Distilleries.FindAsync(id);

            if (Distillery != null)
            {
                _context.Distilleries.Remove(Distillery);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
