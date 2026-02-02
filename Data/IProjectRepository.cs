using Zadanie.Models;

namespace Zadanie.Data
{
    // Interface pre pracu s projektami
    public interface IProjectRepository
    {
        List<Project> GetAll();

        Project? GetById(int id);

        void Add(Project project);

        void Update(Project project);

        void Delete(int id);

        void Save();
    }
}
