using Zadanie.Data;
using Zadanie.Models;

namespace Zadanie.Services
{
    /// validácia, business rules
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;

        // Konštruktor s Dependency Injection
        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        // Získa všetky projekty
        public List<Project> GetAllProjects()
        {
            return _projectRepository.GetAll();
        }

        // Získa projekt podľa ID
        public Project? GetProjectById(int id)
        {
            return _projectRepository.GetById(id);
        }

        // Vytvorí nový projekt s validáciou
        public bool CreateProject(Project project, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validácia
            if (!ValidateProject(project, out errorMessage))
            {
                return false;
            }

            try
            {
                // Nastav CreatedAt timestamp
                project.CreatedAt = DateTime.Now;

                // Vygeneruj nové ID
                project.Id = GenerateNewId();

                // Ulož do repository
                _projectRepository.Add(project);
                _projectRepository.Save();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Chyba pri ukladaní projektu: {ex.Message}";
                return false;
            }
        }

        // Aktualizuje existujúci projekt s validáciou
        public bool UpdateProject(Project project, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validácia
            if (!ValidateProject(project, out errorMessage))
            {
                return false;
            }

            // Overiť či projekt existuje
            var existingProject = _projectRepository.GetById(project.Id);
            if (existingProject == null)
            {
                errorMessage = $"Projekt s ID {project.Id} neexistuje.";
                return false;
            }

            try
            {
                // Zachovaj pôvodný CreatedAt
                project.CreatedAt = existingProject.CreatedAt;

                // Aktualizuj
                _projectRepository.Update(project);
                _projectRepository.Save();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Chyba pri aktualizácii projektu: {ex.Message}";
                return false;
            }
        }

        // Zmaže projekt
        public bool DeleteProject(int id, out string errorMessage)
        {
            errorMessage = string.Empty;

            var existingProject = _projectRepository.GetById(id);
            if (existingProject == null)
            {
                errorMessage = $"Projekt s ID {id} neexistuje.";
                return false;
            }

            try
            {
                _projectRepository.Delete(id);
                _projectRepository.Save();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Chyba pri mazaní projektu: {ex.Message}";
                return false;
            }
        }

        // Vygeneruje nové unikátne ID (max ID + 1)
        public int GenerateNewId()
        {
            var projects = _projectRepository.GetAll();
            return projects.Any() ? projects.Max(p => p.Id) + 1 : 1;
        }

        /// Validuje projekt podľa business rules
        private bool ValidateProject(Project project, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Povinné pole: Name
            if (string.IsNullOrWhiteSpace(project.Name))
            {
                errorMessage = "Názov projektu je povinný.";
                return false;
            }

            // Name musí mať aspoň 3 znaky
            if (project.Name.Trim().Length < 3)
            {
                errorMessage = "Názov projektu musí mať aspoň 3 znaky.";
                return false;
            }

            // Name max 100 znakov
            if (project.Name.Length > 100)
            {
                errorMessage = "Názov projektu môže mať maximálne 100 znakov.";
                return false;
            }

            // Description max 500 znakov
            if (!string.IsNullOrWhiteSpace(project.Description) && project.Description.Length > 500)
            {
                errorMessage = "Popis projektu môže mať maximálne 500 znakov.";
                return false;
            }

            // Business rule: EndDate nesmie byť skôr ako StartDate
            if (project.StartDate.HasValue && project.EndDate.HasValue)
            {
                if (project.EndDate.Value < project.StartDate.Value)
                {
                    errorMessage = "Dátum ukončenia nesmie byť skôr ako dátum začiatku.";
                    return false;
                }
            }

            return true;
        }
    }
}