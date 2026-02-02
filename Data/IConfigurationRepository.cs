namespace Zadanie.Data
{
    // Interface pre pracu s konfiguraciou aplikacie
    public interface IConfigurationRepository
    {
        // Získa používateľské meno pre prihlásenie
        string GetUsername();

        string GetPassword();

        /// Získa cestu k súboru projektov
        string GetProjectsFilePath();

        // Získa cestu k log súboru
        string GetLogFilePath();

        // Získa minimálnu úroveň logovania
        string GetLogMinimumLevel();
    }
}