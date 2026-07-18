using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.PL.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    #region Plans
    public class PlansController : Controller
    {
        private readonly IGenericRepository<Plan> _planRepo;
        private readonly GymDbContext _dbContext;
        public PlansController(IGenericRepository<Plan> planrepo) =>
            //_planRepo = new PlanRepository();
            _planRepo = planrepo;

        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var plans = await _planRepo.GetALLAsync(ct: ct);
            return View(plans);
        }
        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var plan = await _planRepo.GetByIdAsync(id , ct );
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
    #endregion
}
