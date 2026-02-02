using Zadanie.Data;
using Zadanie.Models;

namespace Zadanie.Services
{
    // Interface pre business logiku projektov
    public interface IProjectService
    {
        // Získa všetky projekty
        List<Project> GetAllProjects();

        // Získa projekt podľa ID
        Project? GetProjectById(int id);

        // Vytvorí nový projekt
        /// <param name="project">Projekt na vytvorenie</param>
        /// <param name="errorMessage">Chybová správa ak validácia zlyhá</param>
        /// <returns>True ak sa projekt vytvoril, inak False</returns>
        bool CreateProject(Project project, out string errorMessage);

        /// Aktualizuje existujúci projekt
        bool UpdateProject(Project project, out string errorMessage);

        // Zmaže projekt
        bool DeleteProject(int id, out string errorMessage);

        // Vygeneruje nové unikátne ID pre projekt
        int GenerateNewId();
    }
}
