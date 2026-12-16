using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_GymManagement.Services;
using MVC_GymManagement.ViewModels.MemberShips;

namespace MVC_GymManagement.Controllers
{
    [Authorize]
    public class MemberShipcontroller : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipcontroller(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _memberShipService.GetAllMemberShipsAsync(ct));

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await LoadDropDownsAsync(ct);
            var model = new CreateMemberShipViewModel
            {
                MemberId = memberId ?? 0
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            var result = await _memberShipService.CreateMemberShipAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Membership can not be created. Check that the plan is active and the start date is not in the past.");
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _memberShipService.CancelMemberShipAsync(memberId, ct);
            if (result)
                TempData["SuccessMessage"] = "Membership cancelled successfully";
            else
                TempData["ErrorMessage"] = "Membership can not be cancelled";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task LoadDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetActivePlansForDropDownAsync(ct), "Id", "Name");
        }
    }
}
