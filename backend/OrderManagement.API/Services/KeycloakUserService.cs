using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OrderManagement.API.DTOs;

namespace OrderManagement.API.Services;

public interface IKeycloakUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(string userId);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<bool> UpdateUserEnabledStatusAsync(string userId, bool enabled);
    Task<bool> AssignRoleToUserAsync(string userId, string role);
    Task<IEnumerable<string>> GetUserRolesAsync(string userId);
}

public class KeycloakUserService : IKeycloakUserService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<KeycloakUserService> _logger;
    private readonly string _keycloakUrl;
    private readonly string _realm;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public KeycloakUserService(
        HttpClient httpClient, 
        IConfiguration configuration, 
        ILogger<KeycloakUserService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _keycloakUrl = configuration["Keycloak:Authority"] ?? "";
        _realm = configuration["Keycloak:Realm"] ?? "";
        _clientId = configuration["Keycloak:AdminClientId"] ?? "";
        _clientSecret = configuration["Keycloak:AdminClientSecret"] ?? "";
    }

    private async Task<string> GetAdminAccessTokenAsync()
    {
        var tokenEndpoint = $"{_keycloakUrl}/realms/{_realm}/protocol/openid-connect/token";
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", _clientId),
            new KeyValuePair<string, string>("client_secret", _clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        });

        var response = await _httpClient.PostAsync(tokenEndpoint, content);
        response.EnsureSuccessStatusCode();
        
        var jsonResponse = await response.Content.ReadAsStringAsync();
        var tokenResponse = JsonSerializer.Deserialize<JsonElement>(jsonResponse);
        return tokenResponse.GetProperty("access_token").GetString() ?? "";
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync($"{_keycloakUrl}/admin/realms/{_realm}/users");
        response.EnsureSuccessStatusCode();
        
        var jsonResponse = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<List<UserDto>>(jsonResponse) ?? new List<UserDto>();
        
        return users;
    }

    public async Task<UserDto?> GetUserByIdAsync(string userId)
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync($"{_keycloakUrl}/admin/realms/{_realm}/users/{userId}");
        
        if (!response.IsSuccessStatusCode)
            return null;
        
        var jsonResponse = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserDto>(jsonResponse);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var userPayload = new
        {
            username = createUserDto.Username,
            email = createUserDto.Email,
            firstName = createUserDto.FirstName,
            lastName = createUserDto.LastName,
            enabled = true,
            credentials = new[]
            {
                new
                {
                    type = "password",
                    value = createUserDto.TemporaryPassword,
                    temporary = true
                }
            },
            requiredActions = new[] { "UPDATE_PASSWORD" }
        };
        
        var content = new StringContent(JsonSerializer.Serialize(userPayload), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_keycloakUrl}/admin/realms/{_realm}/users", content);
        response.EnsureSuccessStatusCode();
        
        _logger.LogInformation("User {Username} created in Keycloak", createUserDto.Username);
        
        // Return created user (would need to parse location header to get ID)
        return new UserDto
        {
            Username = createUserDto.Username,
            Email = createUserDto.Email,
            FirstName = createUserDto.FirstName,
            LastName = createUserDto.LastName,
            Enabled = true
        };
    }

    public async Task<bool> UpdateUserEnabledStatusAsync(string userId, bool enabled)
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var payload = new { enabled };
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PutAsync($"{_keycloakUrl}/admin/realms/{_realm}/users/{userId}", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> AssignRoleToUserAsync(string userId, string role)
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // This is a simplified implementation
        // In production, you would need to:
        // 1. Get the role representation
        // 2. Assign it to the user via the role mapping endpoint
        _logger.LogInformation("Assigning role {Role} to user {UserId}", role, userId);
        
        return true; // Placeholder
    }

    public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
    {
        var token = await GetAdminAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.GetAsync($"{_keycloakUrl}/admin/realms/{_realm}/users/{userId}/role-mappings/realm");
        
        if (!response.IsSuccessStatusCode)
            return new List<string>();
        
        var jsonResponse = await response.Content.ReadAsStringAsync();
        var roles = JsonSerializer.Deserialize<List<JsonElement>>(jsonResponse) ?? new List<JsonElement>();
        
        return roles.Select(r => r.GetProperty("name").GetString() ?? "").ToList();
    }
}
