namespace BuyBooksOnline.Web.Services
{
    public interface IFirebaseAuthService
    {
        Task<AuthResult?> SignInAsync(string email, string password);
        Task<AuthResult?> SignUpAsync(string email, string password);
    }
}
