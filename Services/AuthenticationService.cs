using Zadanie.Data;

namespace Zadanie.Services
{
    // Služba pre autentifikáciu používateľov
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IConfigurationRepository _configRepository;

        // Konštruktor s Dependency Injection
        public AuthenticationService(IConfigurationRepository configRepository)
        {
            _configRepository = configRepository;
        }

        // Overí prihlasovacie údaje proti config.xml
        public bool ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            try
            {
                var configUsername = _configRepository.GetUsername();
                var configPassword = _configRepository.GetPassword();

                // Jednoduché porovnanie (pre produkciu by si mal používať hash!)
                return username.Trim().Equals(configUsername, StringComparison.Ordinal) &&
                       password.Equals(configPassword, StringComparison.Ordinal);
            }
            catch
            {
                // Ak nastane chyba pri čítaní konfigurácie, neprihlasuj
                return false;
            }
        }
    }
}
