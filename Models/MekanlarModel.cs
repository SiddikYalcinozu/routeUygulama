using Microsoft.AspNetCore.Mvc;

[Route("Mekan")]
public class MekanlarController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        return Content("Mekanlar sayfasına hoş geldiniz!");
    }

    [HttpGet("{id:int}/maras-teras")]
    public IActionResult Detay(int id=5)
    {
        return Content($"Mekan detay sayfasına hoş geldiniz! Mekan ID: {id}");
    }
}