using Microsoft.AspNetCore.Mvc;
using RepairRequestApp.Models;
namespace RepairRequestApp.Controllers
{
    public class RepairRequestController:Controller
    {
        private readonly ApplicationContext _context;
        public RepairRequestController(ApplicationContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Index(RepairRequest repairRequest)
        {
            if (ModelState.IsValid)
            {
                _context.RepairRequests.Add(repairRequest);
                _context.SaveChanges();
                ViewBag.Message = "Thanks, we recived your request";
                return View();
            }
            return View("Index");
        }
        public IActionResult List(string searchString, string deviceType)
        {
            var messages = from r in _context.RepairRequests
                           select r;
            if (!string.IsNullOrEmpty(searchString)) 
            { 
                messages=messages.Where(r=> r.Name.Contains(searchString)
                                         ||r.Phone.Contains(searchString)
                                         ||r.Type.Contains(searchString));
            }
            if (!string.IsNullOrEmpty(deviceType))
            {
                messages = messages.Where(r => r.Type == deviceType);
            }
            return View(messages.ToList());
        }

        public IActionResult Delete(int id)
        {
            var repairrequest = _context.RepairRequests.FirstOrDefault(x => x.Id == id);
            if (repairrequest != null)
            {
                _context.RepairRequests.Remove(repairrequest);
                _context.SaveChanges();
            }
            return RedirectToAction("List");
        }
        //Показать форму с текушими данными
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var repairrequest = _context.RepairRequests.FirstOrDefault(x => x.Id == id);
            if (repairrequest == null) return NotFound();
            return View(repairrequest); //передаем в форму данные
        }
        //Принять изменения из формы
        [HttpPost]
        public IActionResult Edit(RepairRequest repairrequest)
        {

            if (ModelState.IsValid)
            {
                _context.RepairRequests.Update(repairrequest);
                _context.SaveChanges();
                return RedirectToAction("List");    
            }
            return View(repairrequest);
        }

        [HttpGet]
        public IActionResult Search (string? name, string? type)
        {
            var query=_context.RepairRequests.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(r => r.Name.Contains(name));
            }

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(r => r.Type.Contains(type));
            }
            var result = query.ToList();    
            return View(result);
        }
    }
}
