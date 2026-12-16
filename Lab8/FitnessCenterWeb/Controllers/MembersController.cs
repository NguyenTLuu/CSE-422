using FitnessCenterLibrary;
using FitnessCenterLibrary.Factories;
using FitnessCenterLibrary.Services;
using FitnessCenterWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FitnessCenterWeb.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    // GET: Members
    [HttpGet]
    public IActionResult Index(string? keyword)
    {
        ViewBag.Keyword = keyword;

        var members = _memberService.Search(keyword);

        return View(members);
    }

    // GET: Members/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new MemberFormViewModel());
    }

    // POST: Members/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MemberFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            MembershipPlanFactory factory = model.PlanType switch
            {
                "Basic" => new BasicPlanFactory(),
                "Standard" => new StandardPlanFactory(),
                "VIP" => new VipPlanFactory(),
                _ => throw new ArgumentException("Invalid plan.")
            };

            MembershipPlan plan = factory.CreatePlan();

            Member member = new Member(
                model.Id,
                model.Name,
                plan,
                model.Months);

            _memberService.Add(member);

            TempData["Success"] = "Member added successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return View(model);
    }

    // GET: Members/Edit/1
    [HttpGet]
    public IActionResult Edit(int id)
    {
        Member? member = _memberService.GetById(id);

        if (member == null)
            return NotFound();

        var model = new MemberFormViewModel
        {
            Id = member.Id,
            Name = member.Name,
            PlanType = member.Plan.Name
        };

        return View(model);
    }

    // POST: Members/Edit/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        [Bind("Id,Name")] MemberFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            _memberService.Update(id, model.Name);

            TempData["Success"] = "Member updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return View(model);
    }

    // GET: Members/Delete/1
    [HttpGet]
    public IActionResult Delete(int id)
    {
        Member? member = _memberService.GetById(id);

        if (member == null)
            return NotFound();

        return View(member);
    }

    // POST: Members/Delete/1
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            _memberService.Delete(id);

            TempData["Success"] = "Member deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}