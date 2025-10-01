using Microsoft.AspNetCore.Mvc;
using Task19MVC.Models;
using Task19MVC.DataContext;

namespace Task19MVC.Controllers
{
    public class ClientController : Controller
    {

        public ClientDataContext _context;

        public ClientController(ClientDataContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Clients.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Client clients)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Add(clients);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(clients);
        }

        public IActionResult Edit(string id)
        {
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }

        [HttpPost]
        public IActionResult Edit(Client clients)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Update(clients);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(clients);
        }

        public IActionResult Delete(string id)
        {
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }
            _context.Clients.Remove(client);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Details(string id)
        {

            var clients = _context.Clients.Find(id);
            if (clients == null)
            {
                return NotFound();
            }

            return View(clients);


        }
    }
}



