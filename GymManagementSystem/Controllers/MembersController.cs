using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

       public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IMemberService MemberService { get; }

        // Get BaseUrl/Members/Index
        // Index - List All Members

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }


        // Get BaseUrl/Members/MemberDetails/{Id}
        // MemberDetails - Displays one Member Profile Details

        // Get BaseUrl/Members/HealthRecordDetails/{Id}
        // HealthRecordDetails - Display one Health Record Details

        #region Create Member
        // Get BaseUrl/Members/Create
        // Create - Displays Create Form
        public IActionResult Create()
        {
            return View();
        }

        // Post BaseUrl/Members/Create Member
        // Create - Submit Crate Form
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model , CancellationToken ct) 
        {

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member.";
            }



            return RedirectToAction(nameof(Index));

        }
        
        #endregion

        #region Edit Member
        // Get BaseUrl/Members/Edit/{Id}
        // Edit - Displays Edit Form

        // Post BaseUrl/Members/Edit Member
        // Edit - Submit Edit Form
        #endregion

        #region Delete Member
        // Get BaseUrl/Members/Delete/{Id}
        // Delete - Display Delete Form

        // Post BaseUrl/Members/DeleteConfirmation/{Id}
        // DeleteConfirmation - Submit Delete Form
        #endregion
    }
}
