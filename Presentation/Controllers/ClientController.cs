using BusinessLogic;
using BusinessModels;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class ClientController : Controller
    {
        
        [HttpGet]
        public IActionResult Index()
        {
            var obj = new ClientBL();
            var clients = obj.GetAllClients();
            return View(clients);
        }


        [HttpGet]
        public IActionResult AddClient()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddClient(Client client)
        {
            var obj = new ClientBL();

            var user = obj.AddUpdateEmployee(client);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateClient(int Id)
        {
            var obj = new ClientBL();

            var user = obj.GetClientById(Id);

            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateClientSave(Client client)
        {
            var obj = new ClientBL();

            var user = obj.AddUpdateEmployee(client);

            return RedirectToAction("Index");
        }
    }
}
