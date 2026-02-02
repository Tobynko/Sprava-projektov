using Microsoft.AspNetCore.Mvc;
using Zadanie.Models;
using Zadanie.Services;

namespace Zadanie.Controllers
{
    // Controller pre CRUD operácie s projektami
    // Vyžaduje prihlásenie
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;

        // Konštruktor s Dependency Injection
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // napr /Projects
        // Zobrazí zoznam všetkých projektov
        [HttpGet]
        public IActionResult Index()
        {
            // Kontrola autentifikácie
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            var projects = _projectService.GetAllProjects();
            return View(projects);
        }

        // napr /Projects/Details/5
        // Zobrazí detail projektu
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            var project = _projectService.GetProjectById(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // napr /Projects/Create
        // Zobrazí formulár na vytvorenie projektu
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            return View();
        }

        // napr. /Projects/Create
        // Spracuje vytvorenie projektu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Project project)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            if (!ModelState.IsValid)
            {
                return View(project);
            }

            // Vytvor projekt cez Service (validácia + uloženie)
            if (_projectService.CreateProject(project, out string errorMessage))
            {
                TempData["SuccessMessage"] = "Projekt bol úspešne vytvorený.";
                return RedirectToAction("Index");
            }

            // Chyba - zobraz error message
            ModelState.AddModelError(string.Empty, errorMessage);
            return View(project);
        }

        // napr /Projects/Edit/5
        // Zobrazí formulár na editáciu projektu
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            var project = _projectService.GetProjectById(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // napr /Projects/Edit/5
        // Spracuje editáciu projektu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Project project)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            if (id != project.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(project);
            }

            if (_projectService.UpdateProject(project, out string errorMessage))
            {
                TempData["SuccessMessage"] = "Projekt bol úspešne aktualizovaný.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, errorMessage);
            return View(project);
        }

        // napr /Projects/Delete/5
        // Zobrazí potvrdenie zmazania
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            var project = _projectService.GetProjectById(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // napr /Projects/Delete/5
        // Spracuje zmazanie projektu
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsUserLoggedIn())
            {
                return RedirectToAction("Login", "Login");
            }

            if (_projectService.DeleteProject(id, out string errorMessage))
            {
                TempData["SuccessMessage"] = "Projekt bol úspešne zmazaný.";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = errorMessage;
            return RedirectToAction("Index");
        }

        // kontrola autentifikácie
        private bool IsUserLoggedIn()
        {
            var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated");
            return isAuthenticated == "true";
        }
    }
}
