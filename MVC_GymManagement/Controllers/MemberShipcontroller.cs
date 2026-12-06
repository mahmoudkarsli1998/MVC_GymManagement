using Microsoft.AspNetCore.Mvc;
using MVC_GymManagement.Services;

namespace MVC_GymManagement.Controllers
{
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
    }
}
