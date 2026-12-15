using Microsoft.AspNetCore.Mvc;
using GadgetInventory.Models;
using System.Collections.Generic;

namespace GadgetInventory.Controllers
{
    public class GadgetController : Controller
    {
        // In-memory data storage
        private static List<Gadget> _gadgets = new List<Gadget>
        {
            new Gadget { Id = 1, Brand = "Apple", ModelName = "iPhone 15", Price = 799.00m },
            new Gadget { Id = 2, Brand = "Samsung", ModelName = "Galaxy S24", Price = 849.00m }
        };

        // GET: /Gadget/Index
        public IActionResult Index()
        {
            return View(_gadgets);
        }

        // GET: /Gadget/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Gadget/Create
        [HttpPost]
        public IActionResult Create(Gadget gadget)
        {
            if (ModelState.IsValid)
            {
                gadget.Id = _gadgets.Count > 0 ? _gadgets[^1].Id + 1 : 1;
                _gadgets.Add(gadget);
                return RedirectToAction("Index");
            }
            return View(gadget);
        }
    }
}
