using GymSystem.BLL.Service.InterFaces;
using GymSystem.BLL.ViewModels.MemberViewModels;
using GymSystem.DAL.Date.Models;
using GymSystem.DAL.Repostories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gymsystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemeberService _memeberService;

        public MembersController(IMemeberService memeberService)
        {
            _memeberService = memeberService;
        }

        //Get BaseUrl/Members/Index
        //Index -List all members
        public async Task<IActionResult> Index()
        {
            var members = await _memeberService.GetAllMembersAsync();
            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> createMembes(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);
            var result = await _memeberService.CreateMemberAsync(model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = "Failed to Create Member";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memeberService.GetMemberDetailsById(id, ct);
            if (member == null)

            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
                
        }

        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var result = await _memeberService.GetHealthRecordDetails(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Health Record not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var member = await _memeberService.GetMemberToUpdate(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]

        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memeberService.UpdateMemberDetails(id, model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update member";
            return RedirectToAction(nameof(Index));



        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memeberService.GetMemberDetailsById(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memeberService.DeleteMemberAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = "Failed to delete member";
            return RedirectToAction(nameof(Index));
        }



    }
}
