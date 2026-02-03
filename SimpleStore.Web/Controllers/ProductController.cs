using Microsoft.AspNetCore.Mvc;
using SimpleStore.Core;
using SimpleStore.Services;

public class ProductController : Controller
{
    private readonly ProductService _service;
    public ProductController(ProductService service) => _service = service;

    public IActionResult Index()
    {
        ViewBag.TotalCount = _service.GetCount();
        return View(_service.GetAllProducts());
    }

    public IActionResult Create() => View(new Product());

    [HttpPost]
    public IActionResult Create(Product p)
    {
        if (ModelState.IsValid)
        {
            _service.ProcessCreate(p);
            return RedirectToAction("Index");
        }
        return View(p);
    }

    public IActionResult Edit(int id) => View(_service.GetProduct(id));

    [HttpPost]
    public IActionResult Edit(Product p)
    {
        if (!ModelState.IsValid) return View(p);
        _service.ProcessUpdate(p);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _service.ProcessDelete(id);
        return RedirectToAction("Index");
    }
}