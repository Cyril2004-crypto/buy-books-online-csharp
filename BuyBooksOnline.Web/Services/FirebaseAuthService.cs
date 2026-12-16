using BuyBooksOnline.Web.Services;
using System.Text.Json;
using System.Text;

public class FirebaseAuthService : IFirebaseAuthService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private FirebaseAuthResult? _currentUser;

    public FirebaseAuthService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["Firebase:ApiKey"]!;
    }

    public FirebaseAuthResult? CurrentUser => _currentUser;

    public async Task<AuthResult?> SignInAsync(string email, string password)
    {
        var payload = new { email, password, returnSecureToken = true };
        var response = await _httpClient.PostAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={_apiKey}",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        );
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json).RootElement;
        _currentUser = new FirebaseAuthResult
        {
            IdToken = doc.GetProperty("idToken").GetString()!,
            LocalId = doc.GetProperty("localId").GetString()!,
            Email = doc.GetProperty("email").GetString()!
        };
        return new AuthResult
        {
            IdToken = _currentUser.IdToken,
            LocalId = _currentUser.LocalId,
            Email = _currentUser.Email
        };
    }

    public async Task<AuthResult?> SignUpAsync(string email, string password)
    {
        var payload = new { email, password, returnSecureToken = true };
        var response = await _httpClient.PostAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={_apiKey}",
            new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        );
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json).RootElement;
        _currentUser = new FirebaseAuthResult
        {
            IdToken = doc.GetProperty("idToken").GetString()!,
            LocalId = doc.GetProperty("localId").GetString()!,
            Email = doc.GetProperty("email").GetString()!
        };
        return new AuthResult
        {
            IdToken = _currentUser.IdToken,
            LocalId = _currentUser.LocalId,
            Email = _currentUser.Email
        };
    }
}

// Add the missing FirebaseAuthResult class definition to resolve the CS0246 error.  
public class FirebaseAuthResult
{
    public string IdToken { get; set; } = string.Empty;
    public string LocalId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
// Add the missing AuthResult class definition to resolve the CS0246 error.
public class AuthResult
{
    public string IdToken { get; set; } = string.Empty;
    public string LocalId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

