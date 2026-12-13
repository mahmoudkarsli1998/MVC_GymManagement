using Microsoft.AspNetCore.Mvc;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Members;

namespace MVC_GymManagement.Controllers.Members
{
    public class MemberController :  Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members); 
        }

        #region Details
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberViewModel);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (result == false)
            {
                ModelState.AddModelError("", "A Member can not be created");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit - Update

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";

                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if (result == false)
            {
                ModelState.AddModelError("", "Member can not be updated");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Picture
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (photo is null)
                return NotFound();

            // File(...) sends the bytes and closes the stream for us
            return File(photo.Value.Stream, photo.Value.ContentType);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct) 
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null) 
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct) 
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if(result)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = "Member can not be  deleted";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
