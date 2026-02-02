using System.Xml.Linq;
using Zadanie.Models;

namespace Zadanie.Data
{
    /// <summary>
    /// Implementácia Repository pre prácu s projektami v XML súbore
    /// </summary>
    public class XmlProjectRepository : IProjectRepository
    {
        private readonly string _filePath;
        private XDocument _xmlDocument;

        // Konštruktor načíta XML súbor
        public XmlProjectRepository(string filePath)
        {
            _filePath = filePath;
            LoadXmlDocument();
        }

        // Načíta XML dokument zo súboru
        private void LoadXmlDocument()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    _xmlDocument = XDocument.Load(_filePath);
                }
                else
                {
                    // Vytvor nový prázdny XML dokument ak súbor neexistuje
                    _xmlDocument = new XDocument(
                        new XDeclaration("1.0", "utf-8", "yes"),
                        new XElement("Projects")
                    );
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri načítaní súboru projektov: {ex.Message}", ex);
            }
        }

        // Získa všetky projekty z XML
        public List<Project> GetAll()
        {
            try
            {
                var projects = _xmlDocument.Root?
                    .Elements("Project")
                    .Select(ProjectFromXElement)
                    .ToList();

                return projects ?? new List<Project>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri načítaní projektov: {ex.Message}", ex);
            }
        }

        // Získa projekt podľa ID
        public Project? GetById(int id)
        {
            try
            {
                var projectElement = _xmlDocument.Root?
                    .Elements("Project")
                    .FirstOrDefault(x => (int)x.Element("Id")! == id);

                return projectElement != null ? ProjectFromXElement(projectElement) : null;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri hľadaní projektu s ID {id}: {ex.Message}", ex);
            }
        }

        // Pridá nový projekt
        public void Add(Project project)
        {
            try
            {
                var projectElement = ProjectToXElement(project);
                _xmlDocument.Root?.Add(projectElement);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri pridávaní projektu: {ex.Message}", ex);
            }
        }

        // Aktualizuje existujúci projekt
        public void Update(Project project)
        {
            try
            {
                var existingElement = _xmlDocument.Root?
                    .Elements("Project")
                    .FirstOrDefault(x => (int)x.Element("Id")! == project.Id);

                if (existingElement == null)
                {
                    throw new InvalidOperationException($"Projekt s ID {project.Id} neexistuje.");
                }

                // Aktualizuj hodnoty existujúceho elementu
                existingElement.SetElementValue("Name", project.Name);
                existingElement.SetElementValue("Description", project.Description ?? string.Empty);
                existingElement.SetElementValue("StartDate", project.StartDate?.ToString("yyyy-MM-dd") ?? string.Empty);
                existingElement.SetElementValue("EndDate", project.EndDate?.ToString("yyyy-MM-dd") ?? string.Empty);
                existingElement.SetElementValue("CreatedAt", project.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss"));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri aktualizácii projektu: {ex.Message}", ex);
            }
        }

        /// Zmaže projekt podľa ID
        public void Delete(int id)
        {
            try
            {
                var projectElement = _xmlDocument.Root?
                    .Elements("Project")
                    .FirstOrDefault(x => (int)x.Element("Id")! == id);

                if (projectElement == null)
                {
                    throw new InvalidOperationException($"Projekt s ID {id} neexistuje.");
                }

                projectElement.Remove();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri mazaní projektu: {ex.Message}", ex);
            }
        }

        /// Uloží zmeny do XML súboru
        public void Save()
        {
            try
            {
                _xmlDocument.Save(_filePath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri ukladaní do súboru: {ex.Message}", ex);
            }
        }

        // Konvertuje XElement na Project objekt
        private Project ProjectFromXElement(XElement element)
        {
            return new Project
            {
                Id = (int)element.Element("Id")!,
                Name = (string)element.Element("Name")! ?? string.Empty,
                Description = (string?)element.Element("Description"),
                StartDate = ParseNullableDateTime((string?)element.Element("StartDate")),
                EndDate = ParseNullableDateTime((string?)element.Element("EndDate")),
                CreatedAt = DateTime.Parse((string)element.Element("CreatedAt")!)
            };
        }

        // Konvertuje Project objekt na XElement
        private XElement ProjectToXElement(Project project)
        {
            return new XElement("Project",
                new XElement("Id", project.Id),
                new XElement("Name", project.Name),
                new XElement("Description", project.Description ?? string.Empty),
                new XElement("StartDate", project.StartDate?.ToString("yyyy-MM-dd") ?? string.Empty),
                new XElement("EndDate", project.EndDate?.ToString("yyyy-MM-dd") ?? string.Empty),
                new XElement("CreatedAt", project.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss"))
            );
        }

        // Parsuje nullable DateTime zo stringu
        private DateTime? ParseNullableDateTime(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return DateTime.TryParse(value, out DateTime result) ? result : null;
        }
    }
}
