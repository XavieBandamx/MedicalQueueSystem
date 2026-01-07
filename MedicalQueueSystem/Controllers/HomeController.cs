using MedicalQueueSystem.DAL.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace MedicalQueueSystem.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IQueueRepository _queueRepository;
    private readonly IDoctorRepository _doctorRepository;

    public HomeController(
        IDbConnectionFactory connectionFactory,
        IQueueRepository queueRepository,
        IDoctorRepository doctorRepository)
    {
        _connectionFactory = connectionFactory;
        _queueRepository = queueRepository;
        _doctorRepository = doctorRepository;
    }

    public async Task<IActionResult> Index()
    {
        using var conn = _connectionFactory.CreateConnection();
        conn.Open();

        var queue = await _queueRepository.GetFirstAsync(conn);
        var doctor = await _doctorRepository.GetFirstAsync(conn);

        ViewBag.QueueId = queue?.Id;
        ViewBag.DoctorId = doctor?.Id;

        return View();
    }
}
