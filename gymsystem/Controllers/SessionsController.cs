using GymSystem.BLL.Service.InterFaces;
using GymSystem.BLL.ViewModels.SessionsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.PL.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(); 
            return View(sessions);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropListAsync(); 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) 
            {
                await PopulateDropListAsync();
                return View(model);
            }
                
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                await PopulateDropListAsync(); 
                TempData["ErrorMessage"] = "Failed to create session. Please check the input data.";
                return View(model); 
            }
        }

        private async Task PopulateDropListAsync()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
            ViewBag.Categories = new SelectList(await _sessionService.GetCategoriesForDropDownAsync(), "Id", "CategoryName");
        }
    }
}