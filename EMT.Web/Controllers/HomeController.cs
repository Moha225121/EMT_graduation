using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EMT.Web.Models;
using EMT.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace EMT.Web.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context=context;

    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Index()
    {
        var today=DateTime.UtcNow.Date; ViewBag.PatientCount=await _context.Patients.CountAsync(x=>!x.IsArchived); ViewBag.TodayAppointments=await _context.Appointments.CountAsync(x=>x.ScheduledAtUtc>=today&&x.ScheduledAtUtc<today.AddDays(1)); ViewBag.ActiveStaff=await _context.Users.CountAsync(x=>x.IsActive); ViewBag.RecentVisits=await _context.Visits.AsNoTracking().Include(x=>x.Patient).OrderByDescending(x=>x.VisitDateUtc).Take(5).ToListAsync(); return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult AccessDenied()=>View();
    public IActionResult HttpStatus(int code){ViewBag.Code=code;return View("StatusCode");}
}
