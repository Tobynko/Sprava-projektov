using System.Xml.Linq;

namespace Zadanie.Data
{
    // Implementácia pre čítanie konfigurácie z XML súboru
    public class XmlConfigurationRepository : IConfigurationRepository
    {
        private readonly string _configFilePath;
        private readonly XDocument _configDocument;

        /// Konštruktor - načíta XML súbor do pamäte
        /// <param name="configFilePath">Cesta k config.xml súboru</param>
        public XmlConfigurationRepository(string configFilePath = "Storage/config.xml")
        {
            _configFilePath = configFilePath;

            try
            {
                // XDocument.Load načíta celý XML súbor
                _configDocument = XDocument.Load(_configFilePath);
            }
            catch (FileNotFoundException)
            {
                throw new FileNotFoundException($"Konfiguračný súbor nebol najdený: {_configFilePath}");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Chyba pri načítaní konfigurácie: {ex.Message}", ex);
            }
        }

        // Získa hodnotu elementu z XML
        private string GetConfigValue(string sectionName, string elementName)
        {
            try
            {
                // LINQ to XML - navigácia: Root -> Section -> Element
                var value = _configDocument.Root?
                    .Element(sectionName)?
                    .Element(elementName)?
                    .Value;

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException(
                        $"Konfiguračná hodnota '{sectionName}/{elementName}' nie je nastavená.");
                }

                return value;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Chyba pri čítaní konfigurácie '{sectionName}/{elementName}': {ex.Message}", ex);
            }
        }

        public string GetUsername()
        {
            return GetConfigValue("Authentication", "Username");
        }

        public string GetPassword()
        {
            return GetConfigValue("Authentication", "Password");
        }

        public string GetProjectsFilePath()
        {
            return GetConfigValue("DataStorage", "ProjectsFilePath");
        }

        public string GetLogFilePath()
        {
            return GetConfigValue("Logging", "LogFilePath");
        }

        public string GetLogMinimumLevel()
        {
            return GetConfigValue("Logging", "MinimumLevel");
        }
    }
}