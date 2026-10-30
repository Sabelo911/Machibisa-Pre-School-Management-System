using Microsoft.AspNetCore.Mvc;
using Preschool.Infrastructure.Data;

namespace Preschool.Web.Controllers;

public class HealthController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<HealthController> _logger;

    public HealthController(AppDbContext db, ILogger<HealthController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public IActionResult Index()
    {
        bool dbConnected;
        try
        {
            dbConnected = _db.Database.CanConnect();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Health check could not reach database");
            dbConnected = false;
        }

        return Json(new
        {
            status = "OK",
            dbConnected,
            timeUtc = DateTime.UtcNow
        });
    }
}