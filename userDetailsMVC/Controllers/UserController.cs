using Microsoft.AspNetCore.Mvc;
using UserDetailsMvc.Data;
using UserDetailsMvc.Models;

namespace UserDetailsMvc.Controllers;

public class UserController : Controller
{
    private readonly UserRepository _repo;

    public UserController(UserRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Countries = await _repo.GetCountriesAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetStates(int countryId)
    {
        var states = await _repo.GetStatesByCountryAsync(countryId);
        return Json(states);
    }

    [HttpGet]
    public async Task<IActionResult> GetCities(int stateId)
    {
        var cities = await _repo.GetCitiesByStateAsync(stateId);
        return Json(cities);
    }

    [HttpPost]
    public async Task<IActionResult> SaveUsers([FromBody] List<UserDetailViewModel> users)
    {
        if (users == null || users.Count == 0)
        {
            return BadRequest(new { success = false, message = "At least one user form is required." });
        }

        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    k => k.Key,
                    v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { success = false, message = "Validation failed.", errors });
        }

        var insertedCount = await _repo.SaveUsersBulkAsync(users);
        return Ok(new { success = true, message = $"{insertedCount} user(s) saved successfully in a single call!" });
    }
}