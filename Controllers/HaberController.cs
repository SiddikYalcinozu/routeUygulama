using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using routeUygulama.Models;
using routeUygulama.data; // Veritabanı sınıfına erişim için

namespace routeUygulama.Controllers;

public class HaberController : Controller
{
    // t harfi olmayan versiyonu kullanıyoruz
    private readonly RouteDbContex _context;

    public HaberController(RouteDbContex context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Veritabanından haberleri çekiyoruz
        var haberler = _context.Haberler.ToList();
        return View(haberler);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}