using FitnessCenterLibrary;
using FitnessCenterLibrary.Repositories;
using FitnessCenterLibrary.Services;
using FitnessCenterWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FitnessCenterWeb.Controllers;

public class FitnessClassesController : Controller
{
    private readonly IFitnessClassService _classService;
    private readonly IMemberService _memberService;
    private readonly IRepository<Trainer> _trainerRepository;

    public FitnessClassesController(
        IFitnessClassService classService,
        IMemberService memberService,
        IRepository<Trainer> trainerRepository)
    {
        _classService = classService;
        _memberService = memberService;
        _trainerRepository = trainerRepository;
    }

    // GET: FitnessClasses
    [HttpGet]
    public IActionResult Index(int? trainerId, DateTime? date)
    {
        LoadTrainers(trainerId);

        ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");

        var classes = _classService.Filter(trainerId, date);

        return View(classes);
    }

    // GET: FitnessClasses/Create
    [HttpGet]
    public IActionResult Create()
    {
        LoadTrainers();

        return View(new FitnessClassFormViewModel());
    }

    // POST: FitnessClasses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(FitnessClassFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                Trainer trainer = GetTrainer(model.TrainerId);

                FitnessClass fitnessClass = new FitnessClass(
                    model.Name,
                    trainer,
                    model.Capacity,
                    model.StartTime,
                    model.EndTime,
                    model.Id);

                _classService.Add(fitnessClass);

                TempData["Success"] =
                    "Class added successfully.";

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
        }

        LoadTrainers(model.TrainerId);

        return View(model);
    }

    // GET: FitnessClasses/Edit/1
    [HttpGet]
    public IActionResult Edit(int id)
    {
        FitnessClass? fitnessClass =
            _classService.GetById(id);

        if (fitnessClass == null)
            return NotFound();

        var model = new FitnessClassFormViewModel
        {
            Id = fitnessClass.Id,
            Name = fitnessClass.Name,
            TrainerId = fitnessClass.Trainer.Id,
            Capacity = fitnessClass.Capacity,
            StartTime = fitnessClass.StartTime,
            EndTime = fitnessClass.EndTime
        };

        LoadTrainers(model.TrainerId);

        return View(model);
    }

    // POST: FitnessClasses/Edit/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        FitnessClassFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                Trainer trainer = GetTrainer(model.TrainerId);

                _classService.Update(
                    id,
                    model.Name,
                    trainer,
                    model.Capacity,
                    model.StartTime,
                    model.EndTime);

                TempData["Success"] =
                    "Class updated successfully.";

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
        }

        LoadTrainers(model.TrainerId);

        return View(model);
    }

    // GET: FitnessClasses/Delete/1
    [HttpGet]
    public IActionResult Delete(int id)
    {
        FitnessClass? fitnessClass =
            _classService.GetById(id);

        if (fitnessClass == null)
            return NotFound();

        return View(fitnessClass);
    }

    // POST: FitnessClasses/Delete/1
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        try
        {
            _classService.Delete(id);

            TempData["Success"] =
                "Class deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: FitnessClasses/Book/1
    [HttpGet]
    public IActionResult Book(int id)
    {
        FitnessClass? fitnessClass =
            _classService.GetById(id);

        if (fitnessClass == null)
            return NotFound();

        ViewBag.FitnessClass = fitnessClass;

        LoadMembers();

        return View(new BookingViewModel
        {
            ClassId = id
        });
    }

    // POST: FitnessClasses/Book/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Book(
        int id,
        BookingViewModel model)
    {
        if (id != model.ClassId)
            return BadRequest();

        FitnessClass? fitnessClass =
            _classService.GetById(model.ClassId);

        if (fitnessClass == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _classService.BookClass(
                    model.ClassId,
                    model.MemberId);

                TempData["Success"] =
                    "Class booked successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewBag.FitnessClass = fitnessClass;

        LoadMembers(model.MemberId);

        return View(model);
    }

    // GET: FitnessClasses/Cancel/1
    [HttpGet]
    public IActionResult Cancel(int id)
    {
        FitnessClass? fitnessClass =
            _classService.GetById(id);

        if (fitnessClass == null)
            return NotFound();

        return View(fitnessClass);
    }

    // POST: FitnessClasses/Cancel/1
    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public IActionResult CancelConfirmed(int id)
    {
        try
        {
            _classService.CancelClass(id);

            TempData["Success"] =
                "Class cancelled successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // Helper methods
    private void LoadTrainers(int? selectedId = null)
    {
        ViewBag.Trainers = new SelectList(
            _trainerRepository.GetAll(),
            "Id",
            "Name",
            selectedId);
    }

    private void LoadMembers(int? selectedId = null)
    {
        ViewBag.Members = new SelectList(
            _memberService.GetAll(),
            "Id",
            "Name",
            selectedId);
    }

    private Trainer GetTrainer(int id)
    {
        return _trainerRepository.GetById(id)
            ?? throw new InvalidOperationException(
                "Trainer not found.");
    }
}