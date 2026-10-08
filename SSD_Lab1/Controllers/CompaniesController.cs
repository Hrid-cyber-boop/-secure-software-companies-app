// I, Mashrur Alam, student number 000936961, certify that this material is my
// original work. No other person's work has been used without due
// acknowledgement and I have not made my work available to anyone else.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSD_Lab1.Data;
using SSD_Lab1.Models;

namespace SSD_Lab1.Controllers
{
    /// <summary>
    /// CompaniesController manages company entities.
    /// Per lab security requirements:
    /// - Unauthenticated users are prevented from accessing any action in this controller.
    /// - Employees have read-only access (Index, Details).
    /// - Supervisors have full access (Index, Details, Create, Edit, Delete).
    /// </summary>
    [Authorize] // Enforces authentication at the controller level
    public class CompaniesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CompaniesController> _logger;

        public CompaniesController(ApplicationDbContext context, ILogger<CompaniesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Companies
        // Accessible by both Supervisors and Employees (read-only for Employees)
        [Authorize(Roles = "Supervisor,Employee")]
        public async Task<IActionResult> Index()
        {
            var companies = await _context.Companies
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(companies);
        }

        // GET: Companies/Details/5
        // Accessible by both Supervisors and Employees
        [Authorize(Roles = "Supervisor,Employee")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        // GET: Companies/Create
        // Restricted to Supervisors only
        [Authorize(Roles = "Supervisor")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Companies/Create
        // Restricted to Supervisors only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> Create([Bind("Id,Name,YearsInBusiness,Website,Province")] Company company)
        {
            if (ModelState.IsValid)
            {
                _context.Add(company);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Company '{CompanyName}' created successfully by user {User}", company.Name, User.Identity?.Name);
                TempData["SuccessMessage"] = $"Company '{company.Name}' created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(company);
        }

        // GET: Companies/Edit/5
        // Restricted to Supervisors only
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var company = await _context.Companies.FindAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        // POST: Companies/Edit/5
        // Restricted to Supervisors only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,YearsInBusiness,Website,Province")] Company company)
        {
            if (id != company.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(company);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Company ID {CompanyId} updated by user {User}", company.Id, User.Identity?.Name);
                    TempData["SuccessMessage"] = $"Company '{company.Name}' updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompanyExists(company.Id))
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
            return View(company);
        }

        // GET: Companies/Delete/5
        // Restricted to Supervisors only
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        // POST: Companies/Delete/5
        // Restricted to Supervisors only
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Supervisor")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company != null)
            {
                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Company ID {CompanyId} deleted by user {User}", id, User.Identity?.Name);
                TempData["SuccessMessage"] = $"Company '{company.Name}' deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CompanyExists(int id)
        {
            return _context.Companies.Any(e => e.Id == id);
        }
    }
}