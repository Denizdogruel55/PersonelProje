using Microsoft.AspNetCore.Mvc;
using PersonelProje.Data;
using PersonelProje.Models;

namespace PersonelProje.Controllers;

public class PersonelController : Controller
{
    private readonly PersonelContext _context;
    public PersonelController(PersonelContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var values = _context.personels.ToList();
        return View(values);
    }
    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Ekle(Personel p)
    {
        _context.personels.Add(p);
        _context.SaveChanges();
        return RedirectToAction("Index");

    }
    public IActionResult Sil(int id)
    {
        var value = _context.personels.Find(id);
        _context.personels.Remove(value);
        _context.SaveChanges();
        return RedirectToAction("Index");

    }
    [HttpGet]
    public IActionResult Guncelle(int id)
    {
        var values = _context.personels.Find(id);

        return View(values);
    } [HttpPost]
    public IActionResult Guncelle(Personel p)
    {
        _context.personels.Update(p);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}