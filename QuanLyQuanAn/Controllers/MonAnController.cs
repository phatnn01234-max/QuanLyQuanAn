using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class MonAnController : Controller
{
    private readonly AppDbContext _context;

    public MonAnController(AppDbContext context)
    {
        _context = context;
    }

    // INDEX + SEARCH + FILTER
    public IActionResult Index(string search, string category)
    {
        var ds = _context.MonAns.AsQueryable();

        // TÌM KIẾM
        if (!string.IsNullOrEmpty(search))
        {
            ds = ds.Where(x => x.TenMon.Contains(search));
        }

        // LỌC THEO LOẠI (nếu bạn có cột Loai)
        if (!string.IsNullOrEmpty(category) && category != "all")
        {
            ds = ds.Where(x => x.Loai == category);
        }

        return View(ds.ToList());
    }

    // CREATE
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(MonAn mon)
    {
        _context.MonAns.Add(mon);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.MonAns.Find(id);
        if (item != null)
        {
            _context.MonAns.Remove(item);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }

    // EDIT
    public IActionResult Edit(int id)
    {
        var item = _context.MonAns.Find(id);
        return View(item);
    }

    [HttpPost]
    public IActionResult Edit(MonAn mon)
    {
        _context.MonAns.Update(mon);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}