using Microsoft.AspNetCore.Mvc;

[Route("Yiyecek")]
public class YemeklerController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return Content("Yemekler sayfasına hoş geldiniz!");
    }

    [HttpGet("maras-dondurma")]
    public IActionResult Detay()
    {
        return Content("Maraş Dondurması sayfasına hoş geldiniz!");
    }
}