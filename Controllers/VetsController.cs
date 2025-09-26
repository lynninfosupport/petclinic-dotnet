using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetClinic.Data.Repositories;
using PetClinic.Models;

namespace PetClinic.Controllers;

public class VetsController : Controller
{
    private const string ViewsVetsCreateOrUpdateForm = "CreateOrUpdateVetForm";
    private readonly IVetRepository _vetRepository;
    private readonly ISpecialtyRepository _specialtyRepository;
    private readonly ILogger<VetsController> _logger;

    public VetsController(IVetRepository vetRepository, ISpecialtyRepository specialtyRepository, ILogger<VetsController> logger)
    {
        _vetRepository = vetRepository;
        _specialtyRepository = specialtyRepository;
        _logger = logger;
    }

    /// <summary>
    /// Display form to create new veterinarian
    /// </summary>
    [HttpGet("/vets/new")]
    public async Task<IActionResult> Create()
    {
        var vet = new Vet();
        await PopulateSpecialtyDropdown();
        return View(ViewsVetsCreateOrUpdateForm, vet);
    }

    /// <summary>
    /// Process creation form for new veterinarian
    /// </summary>
    [HttpPost("/vets/new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName")] Vet vet, int[] specialtyIds)
    {
        if (!ModelState.IsValid)
        {
            await PopulateSpecialtyDropdown();
            return View(ViewsVetsCreateOrUpdateForm, vet);
        }

        // Add selected specialties to the vet
        if (specialtyIds != null && specialtyIds.Length > 0)
        {
            foreach (var specialtyId in specialtyIds)
            {
                var specialty = await _specialtyRepository.FindByIdAsync(specialtyId);
                if (specialty != null)
                {
                    vet.AddSpecialty(specialty);
                }
            }
        }

        var savedVet = await _vetRepository.SaveAsync(vet);
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Show vet list with pagination - HTML view endpoint
    /// </summary>
    [HttpGet("/vets.html")]
    public async Task<IActionResult> Index(int page = 1)
    {
        // Get paginated vets (matching Spring behavior)
        var paginated = await FindPaginatedAsync(page);
        return AddPaginationModel(page, paginated);
    }

    /// <summary>
    /// Show vet list as JSON - API endpoint (matches Spring @ResponseBody)
    /// </summary>
    [HttpGet("/vets")]
    public async Task<IActionResult> ShowResourcesVetList()
    {
        // Return JSON response with Vets wrapper (matches Spring behavior)
        var vets = new Vets();
        var allVets = await _vetRepository.FindAllAsync();
        vets.VetList.AddRange(allVets);
        return Json(vets);
    }

    /// <summary>
    /// Add pagination model and return vet list view
    /// </summary>
    private IActionResult AddPaginationModel(int page, IEnumerable<Vet> vets)
    {
        var vetsList = vets.ToList();
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(vetsList.Count / 5.0); // Assuming pageSize = 5
        ViewBag.TotalItems = vetsList.Count;
        ViewBag.ListVets = vetsList;
        return View("VetList", vetsList);
    }

    /// <summary>
    /// Find paginated vets (Spring equivalent)
    /// </summary>
    private async Task<IEnumerable<Vet>> FindPaginatedAsync(int page)
    {
        const int pageSize = 5;
        // For now, just get all vets as pagination is implemented simply
        var allVets = await _vetRepository.FindAllAsync();
        return allVets.Skip((page - 1) * pageSize).Take(pageSize);
    }

    /// <summary>
    /// Populate specialty dropdown list for forms
    /// </summary>
    private async Task PopulateSpecialtyDropdown()
    {
        var specialties = await _specialtyRepository.FindAllAsync();
        ViewBag.Specialties = specialties.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = s.Name
        }).ToList();
    }
}
