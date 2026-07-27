

using GymSystem.DAL.Date.Models;
using GymSystem.DAL.Repostories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IGenericRepository<Plan> planRepsitory;

        public IGenericRepository<Plan> PlanRepsitory => planRepsitory;

        public PlansController(IGenericRepository<Plan> PlanRepsitory)

        {
            planRepsitory = PlanRepsitory;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await PlanRepsitory.GetAllAsync(ct: ct);

            return View(plans); 
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await PlanRepsitory.GetByIdAsync(id, ct);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            else
                return View(plan);
        }
    }
}