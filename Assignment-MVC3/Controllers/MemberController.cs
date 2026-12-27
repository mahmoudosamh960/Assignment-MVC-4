using Assignment_MVC3.Services;
using Assignment_MVC3.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace Assignment_MVC3.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            return View(_memberService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = _memberService.Create(model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var member = _memberService.GetForEdit(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var error = _memberService.Update(id, model);
            if (error is not null)
            {
                ModelState.AddModelError("", error);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var error = _memberService.Delete(id);
            if (error is not null)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted";
            return RedirectToAction(nameof(Index));
        }
    }
}

