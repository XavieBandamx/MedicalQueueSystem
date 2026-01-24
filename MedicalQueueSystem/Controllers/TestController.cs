using MedicalQueueSystem.BLL.Users;
using MedicalQueueSystem.Common.Users;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

[Route("[controller]")]
public class TestController : Controller
{
    private readonly IUserService _userService;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public TestController(IUserService userService, IConfiguration configuration, IHostEnvironment environment)
    {
        _userService = userService;
        _configuration = configuration;
        _environment = environment;
    }

    [HttpGet("Index")]
    public IActionResult Index()
    {
        return Content("TestController OK");
    }

    [HttpGet("SeedAdmin/{key}")]
    public async Task<IActionResult> SeedAdmin(string key)
    {
        try
        {
            if (!_environment.IsDevelopment())
            {
                return RedirectToAction("Index");
            }

            var expectedKey = _configuration["SeedAdminKey"] ?? string.Empty;
            if (string.IsNullOrWhiteSpace(expectedKey) || key != expectedKey)
            {
                return RedirectToAction("Index");
            }

            const string username = "admin";
            const string password = "Admin123$";

            var users = await _userService.GetAllAsync();
            var exists = users?.Any(x => (x.Username ?? string.Empty).Trim().ToLower() == username) ?? false;

            if (exists)
            {
                return Content($"El usuario '{username}' ya existe.");
            }

            var model = new CreateUserRequestDto
            {
                Username = username,
                Name = "System",
                LastName = "Admin",
                Email = "admin@local",
                Password = password,
                Role = "Admin"
            };

            var created = await _userService.CreateAsync(model);
            if (created is null)
            {
                return RedirectToAction("Index");
            }

            return Content($"Admin creado. Username: {username} | Password: {password}");
        }
        catch
        {
            return RedirectToAction("Index");
        }
    }
}
