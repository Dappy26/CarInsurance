
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarInsurance.Models;
using CarInsurance.Data;

public class InsureesController : Controller
{
    private readonly InsuranceContext _context;

    public InsureesController(InsuranceContext context)
    {
        _context = context;
    }

    // GET: INSUREES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Insurees.ToListAsync());
    }

    // GET: INSUREES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var insuree = await _context.Insurees
            .FirstOrDefaultAsync(m => m.Id == id);
        if (insuree == null)
        {
            return NotFound();
        }

        return View(insuree);
    }

    // GET: INSUREES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: INSUREES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,HasFullCoverage,Quote")] Insuree insuree)
    {
        if (ModelState.IsValid)
        {
            // 1. Start with a base rate of $50
            decimal baseQuote = 50m;

            // 2. Calculate Age based on DateOfBirth
            int age = DateTime.Today.Year - insuree.DateOfBirth.Year;
            // Adjust age if they haven't had their birthday yet this year
            if (insuree.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

            if (age <= 18)
            {
                baseQuote += 100m;
            }
            else if (age >= 19 && age <= 25)
            {
                baseQuote += 50m;
            }
            else
            {
                baseQuote += 25m;
            }

            // 3. Car Year Rules
            if (insuree.CarYear < 2000)
            {
                baseQuote += 25m;
            }
            else if (insuree.CarYear > 2015)
            {
                baseQuote += 25m;
            }

            // 4. Car Make and Model Rules (Case-insensitive comparison is safer)
            if (insuree.CarMake.Equals("Porsche", StringComparison.OrdinalIgnoreCase))
            {
                baseQuote += 25m;

                if (insuree.CarModel.Equals("Carrera", StringComparison.OrdinalIgnoreCase))
                {
                    baseQuote += 25m;
                }
            }

            // 5. Speeding Tickets Rule ($10 per ticket)
            baseQuote += (insuree.SpeedingTickets * 10m);

            // 6. DUI Rule (Add 25% to the total)
            if (insuree.DUI)
            {
                baseQuote *= 1.25m; // Multiplies the current total by 125%
            }

            // 7. Full Coverage Rule (Add 50% to the total)
            if (insuree.HasFullCoverage)
            {
                baseQuote *= 1.50m; // Multiplies the current total by 150%
            }

            // Assign the final calculation to the Insuree object's Quote field
            insuree.Quote = baseQuote;

        }
        return View(insuree);
    }

    // GET: INSUREES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var insuree = await _context.Insurees.FindAsync(id);
        if (insuree == null)
        {
            return NotFound();
        }
        return View(insuree);
    }

    // POST: INSUREES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType,Quote")] Insuree insuree)
    {
        if (id != insuree.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(insuree);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InsureeExists(insuree.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(insuree);
    }

    // GET: INSUREES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var insuree = await _context.Insurees
            .FirstOrDefaultAsync(m => m.Id == id);
        if (insuree == null)
        {
            return NotFound();
        }

        return View(insuree);
    }

    // POST: INSUREES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var insuree = await _context.Insurees.FindAsync(id);
        if (insuree != null)
        {
            _context.Insurees.Remove(insuree);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Insurees/Admin
    public async Task<IActionResult> Admin()
    {
        // Pulls all records from the database to display to the administrator
        var insurees = await _context.Insurees.ToListAsync();
        return View(insurees);
    }

    private bool InsureeExists(int? id)
    {
        return _context.Insurees.Any(e => e.Id == id);
    }
}
