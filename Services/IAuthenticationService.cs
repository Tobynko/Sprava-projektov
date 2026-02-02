namespace Zadanie.Services
{
    // Interface pre autentifikačné služby
    public interface IAuthenticationService
    {
        // Overí prihlasovacie údaje používateľa
        bool ValidateCredentials(string username, string password);
    }
}
