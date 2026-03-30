using Microsoft.Extensions.Options;
using Sifc.KeyCloakSvc.Common;
using Sifc.MailingSvc.Services;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Sifc.KeyCloakSvc.Services;

public class KeycloakService : IKeycloakService
{
    private readonly KeycloakSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly IMailService _mailService;
    private string _accessToken;
    private IEmailTemplate _emailTemplate;

    public KeycloakService(
        IOptions<KeycloakSettings> settings,
        HttpClient httpClient,
        IMailService mailService,
        IEmailTemplate emailTemplate)
    {
        _httpClient = httpClient;
        _mailService = mailService;
        _settings = settings.Value;
        _emailTemplate = emailTemplate;
    }

    public async Task<(bool success, string message)> UpdateUserStatusAsync(string userId, string email, bool enabled)
    {
        try
        {
            await GetAccessToken();

            var updateEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}";

            var updateBody = new
            {
                enabled
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PutAsJsonAsync(updateEndpoint, updateBody);

            if (response.IsSuccessStatusCode)
            {
                var status = enabled ? "Activé" : "Désactivé";
                var redendring = await _emailTemplate.RenderTemplateAsync("AccountStateTemplate", new AccountStateDto { State = status });
                var emailResult = await _mailService.SendEmailAsync(email, "État du compte", redendring);

                return (true, $"Utilisateur {status} avec succès");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la mise à jour du statut de l'utilisateur : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la mise à jour du statut de l'utilisateur : {ex.Message}");
        }
    }

    public async Task<UserCreationResult> CreateUserWithEmailAsync(
        bool? enqueteurUser,
        string[]? communeLibelles,
        Guid[]? communeIds,
        string username,
        string email,
        string[] roles,
        string firstname,
        string lastname, 
        string url,
        string? communeAttribute = "communeId")
    {
        try
        {
            await GetAccessToken();
            var userEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users";
            var tempPassword = GenerateTemporaryPassword();
            var attributes = new Dictionary<string, List<string>>();

            if (enqueteurUser.HasValue && enqueteurUser == true)
            {
                attributes.Add("typeUser", new List<string> { "EnqueteurCommunal" });
            }

            // Handle multiple communes
            if (communeIds != null && communeIds.Length > 0)
            {
                attributes.Add($"{communeAttribute}", communeIds.Select(id => id.ToString()).ToList());
            }

            if (communeLibelles != null && communeLibelles.Length > 0)
            {
                attributes.Add("communeLibelle", communeLibelles.ToList());
            }

            var newUser = new
            {
                username,
                email,
                enabled = true,
                firstName = firstname,
                lastName = lastname,
                requiredActions = new[] { "VERIFY_EMAIL", "UPDATE_PASSWORD" },
                credentials = new[]
                {
               new
               {
                   type = "password",
                   value = tempPassword,
                   temporary = true
               }
           },
                realmRoles = roles ?? new string[0], // Use all roles
                attributes = attributes
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);
            var response = await _httpClient.PostAsJsonAsync(userEndpoint, newUser);

            if (response.IsSuccessStatusCode)
            {
                var locationHeader = response.Headers.Location?.ToString();
                var userId = locationHeader?.Split('/').LastOrDefault();

                if (!string.IsNullOrEmpty(userId))
                {
                    // Assign all roles to user
                    bool allRolesAssigned = true;
                    var failedRoles = new List<string>();

                    if (roles != null && roles.Length > 0)
                    {
                        foreach (var role in roles)
                        {
                            var roleAssignmentResult = await AssignRoleToUserAsync(userId, role);
                            if (!roleAssignmentResult)
                            {
                                allRolesAssigned = false;
                                failedRoles.Add(role);
                            }
                        }
                    }

                    if (!allRolesAssigned)
                    {
                        await DeleteUserAsync(userId);
                        return new UserCreationResult
                        {
                            Success = false,
                            Message = $"Utilisateur créé mais l'attribution des rôles a échoué pour: {string.Join(", ", failedRoles)}. L'utilisateur a été supprimé.",
                            UserId = null,
                            TempPassword = null
                        };
                    }
                }

                _ = Task.Run(async () =>
                {
                    var redendring = await _emailTemplate.RenderTemplateAsync("AccountCreatedTemplate", new AccountCreatedDto { Email = email, TempPassword = tempPassword, Url = url });
                    var emailResult = await _mailService.SendEmailAsync(email, "Compte Créé", redendring);
                    if (!emailResult.Success)
                    {
                        await DeleteUserAsync(userId);
                    }
                });

                var roleNames = roles != null && roles.Length > 0 ? string.Join(", ", roles) : "aucun rôle";
                return new UserCreationResult
                {
                    Success = true,
                    Message = $"Utilisateur créé avec succès avec les rôles '{roleNames}' et email envoyé à {email}",
                    UserId = userId,
                    TempPassword = tempPassword
                };
            }

            var error = await response.Content.ReadAsStringAsync();

            var translatedMessage = TranslateKeycloakError(error, response.StatusCode);

            return new UserCreationResult
            {
                Success = false,
                Message = translatedMessage,
                UserId = null,
                TempPassword = null
            };

        }
        catch (Exception ex)
        {
            return new UserCreationResult
            {
                Success = false,
                Message = $"Erreur : {ex.Message}",
                UserId = null,
                TempPassword = null
            };
        }
    }

    public async Task<string> GetUserIdAsync(string username, string email)
    {
        try
        {
            await GetAccessToken();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            // Check by username
            var usernameResponse = await _httpClient.GetAsync(
                $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users?username={username}&exact=true");

            if (usernameResponse.IsSuccessStatusCode)
            {
                var users = await usernameResponse.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>();
                if (users.Any()) return users.First()["id"].ToString();
            }

            // Check by email
            var emailResponse = await _httpClient.GetAsync(
                $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users?email={email}&exact=true");

            if (emailResponse.IsSuccessStatusCode)
            {
                var users = await emailResponse.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>();
                if (users.Any()) return users.First()["id"].ToString();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
    public async Task<(bool exists, string type)> CheckUserExistsAsync(string username, string email)
    {
        try
        {
            await GetAccessToken();

            // Check by username
            var usernameEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users?username={username}&exact=true";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var usernameResponse = await _httpClient.GetAsync(usernameEndpoint);

            if (usernameResponse.IsSuccessStatusCode)
            {
                var users = await usernameResponse.Content.ReadFromJsonAsync<List<object>>();
                if (users.Any())
                {
                    return (true, "nom d'utilisateur");
                }
            }

            // Check by email
            var emailEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users?email={email}&exact=true";
            var emailResponse = await _httpClient.GetAsync(emailEndpoint);

            if (emailResponse.IsSuccessStatusCode)
            {
                var users = await emailResponse.Content.ReadFromJsonAsync<List<object>>();
                if (users.Any())
                {
                    return (true, "email");
                }
            }

            return (false, null);
        }
        catch (Exception ex)
        {
            throw new Exception($"Erreur lors de la vérification de l'existence de l'utilisateur : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> UpdateUserAsync(
        string? userId,
        string username,
        string email,
        string firstname,
        Guid? communeId,
        string communeLibelle)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return (false, "Identifiant utilisateur Keycloak manquant");
            }

            await GetAccessToken();

            var updateEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}";
            var attributes = new Dictionary<string, List<string>>();
            if (communeId.HasValue)
            {
                attributes["communeId"] = new List<string> { communeId.Value.ToString() };
            }

            if (!string.IsNullOrWhiteSpace(communeLibelle))
            {
                attributes["communeLibelle"] = new List<string> { communeLibelle };
            }

            var updateBody = new
            {
                username,
                email,
                firstName = firstname,
                enabled = true,
                attributes
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PutAsJsonAsync(updateEndpoint, updateBody);

            if (response.IsSuccessStatusCode)
            {
                var redendring = await _emailTemplate.RenderTemplateAsync("AccountUpdatedTemplate",
                    new AccountUpdatedDto
                    {
                        Email = email,
                        Username = username,
                        FirstName = firstname,
                        UpdatedDate = DateTime.UtcNow
                    });
                var emailResult = await _mailService.SendEmailAsync(email, "Mise à jour du compte", redendring);

                if (!emailResult.Success)
                {
                    return (true, "Utilisateur mis à jour avec succès, mais l'envoi de l'email a échoué.");
                }

                return (true, "Utilisateur mis à jour avec succès");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la mise à jour de l'utilisateur : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la mise à jour de l'utilisateur : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> UpdateUserWithEmailAsync(
        string? userId,
        string[]? communeLibelles,
        Guid[]? communeIds,
        string username,
        string email,
        string[] roles,
        string firstname,
        string lastname,
        string? communeAttribute = "communeId")
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return (false, "Identifiant utilisateur Keycloak manquant");
            }

            await GetAccessToken();

            var attributeKey = string.IsNullOrWhiteSpace(communeAttribute) ? "communeId" : communeAttribute;
            var attributes = new Dictionary<string, List<string>>();

            if (communeIds != null && communeIds.Length > 0)
            {
                attributes[attributeKey] = communeIds.Select(id => id.ToString()).ToList();
            }

            if (communeLibelles != null && communeLibelles.Length > 0)
            {
                attributes["communeLibelle"] = communeLibelles.ToList();
            }

            var updateEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}";
            var updateBody = new
            {
                username,
                email,
                firstName = firstname,
                lastName = lastname,
                enabled = true,
                attributes
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PutAsJsonAsync(updateEndpoint, updateBody);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Échec de la mise à jour de l'utilisateur : {error}");
            }

            var roleUpdateResult = await UpdateUserRealmRolesAsync(userId, roles);
            if (!roleUpdateResult.success)
            {
                return roleUpdateResult;
            }

            var rendering = await _emailTemplate.RenderTemplateAsync("AccountUpdatedTemplate",
                new AccountUpdatedDto
                {
                    Email = email,
                    Username = username,
                    FirstName = firstname,
                    UpdatedDate = DateTime.UtcNow
                });

            var emailResult = await _mailService.SendEmailAsync(email, "Mise à jour du compte", rendering);
            if (!emailResult.Success)
            {
                return (true, "Utilisateur mis à jour mais l'envoi de l'email a échoué.");
            }

            return (true, "Utilisateur mis à jour avec succès");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la mise à jour de l'utilisateur : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> DeleteUserAsync(string userId)
    {
        try
        {
            await GetAccessToken();

            var deleteEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.DeleteAsync(deleteEndpoint);

            if (response.IsSuccessStatusCode)
            {
                return (true, "Utilisateur supprimé avec succès");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la suppression de l'utilisateur : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la suppression de l'utilisateur : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> UpdateUserPasswordAsync(string userId, string newPassword)
    {
        try
        {
            await GetAccessToken();

            var endpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}/reset-password";

            var passwordPayload = new
            {
                type = "password",
                value = newPassword,
                temporary = false
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PutAsJsonAsync(endpoint, passwordPayload);

            if (response.IsSuccessStatusCode)
            {
                return (true, "Mot de passe modifié avec succès.");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la modification du mot de passe : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la modification du mot de passe : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> CreateRoleAsync(string roleName, string description = null, bool isComposite = false)
    {
        try
        {
            await GetAccessToken();

            var roleEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles";

            var rolePayload = new
            {
                name = roleName,
                description = description ?? $"Role {roleName}",
                composite = isComposite,
                clientRole = false
            };

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PostAsJsonAsync(roleEndpoint, rolePayload);

            if (response.IsSuccessStatusCode)
            {
                return (true, $"Rôle '{roleName}' créé avec succès");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return (false, $"Le rôle '{roleName}' existe déjà");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la création du rôle : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la création du rôle : {ex.Message}");
        }
    }


    public async Task<(bool success, string message)> AddPermissionsToCompositeRoleAsync(
     string compositeRoleName,
     string[] permissionNames)
    {
        try
        {
            await GetAccessToken();

            var normalizedPermissionNames = permissionNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (normalizedPermissionNames.Length == 0)
            {
                return (true, $"Aucune permission à associer au rôle '{compositeRoleName}'");
            }

            // Resolve existing permissions in one request instead of N role lookups.
            var permissionLookup = await GetRoleRepresentationsByNameAsync(normalizedPermissionNames);
            var missingPermissions = normalizedPermissionNames
                .Where(permissionName => !permissionLookup.ContainsKey(permissionName))
                .ToArray();

            if (missingPermissions.Length > 0)
            {
                // Create missing permissions in parallel.
                var createTasks = missingPermissions.Select(async permissionName =>
                {
                    var result = await CreateRoleAsync(
                        permissionName,
                        $"Permission: {permissionName}",
                        isComposite: false);

                    return (permissionName, result.success, result.message);
                });

                var creationResults = await Task.WhenAll(createTasks);
                var creationFailure = creationResults.FirstOrDefault(r => !r.success && !r.message.Contains("existe déjà"));
                if (!string.IsNullOrWhiteSpace(creationFailure.permissionName))
                {
                    return (false, $"Échec de la création de la permission '{creationFailure.permissionName}': {creationFailure.message}");
                }

                // Fetch the newly created permissions in one pass.
                var createdPermissionLookup = await GetRoleRepresentationsByNameAsync(missingPermissions);
                foreach (var permissionName in missingPermissions)
                {
                    if (!createdPermissionLookup.TryGetValue(permissionName, out var createdPermission))
                    {
                        return (false, $"La permission '{permissionName}' n'a pas pu être récupérée après création");
                    }

                    permissionLookup[permissionName] = createdPermission;
                }
            }

            var permissionRoles = normalizedPermissionNames
                .Select(permissionName => permissionLookup[permissionName])
                .ToList();

            // Associate permissions to composite role
            var compositeEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{compositeRoleName}/composites";

            var postRequest = new HttpRequestMessage(HttpMethod.Post, compositeEndpoint);
            postRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            postRequest.Content = JsonContent.Create(permissionRoles);

            var response = await _httpClient.SendAsync(postRequest);

            if (response.IsSuccessStatusCode)
            {
                return (true, $"Permissions ajoutées au rôle '{compositeRoleName}' avec succès");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de l'ajout des permissions : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de l'ajout des permissions : {ex.Message}");
        }
    }


    public async Task<(bool success, string message)> RemovePermissionsFromCompositeRoleAsync(
        string compositeRoleName,
        string[] permissionNames)
    {
        try
        {
            await GetAccessToken();

            // Get all permission role representations (in parallel)
            var roleRepresentationTasks = permissionNames.Select(async permissionName =>
            {
                return await GetRoleRepresentationAsync(permissionName);
            });

            var roleResults = await Task.WhenAll(roleRepresentationTasks);
            var permissionRoles = roleResults.Where(r => r != null).ToList();

            if (!permissionRoles.Any())
            {
                return (false, "Aucune permission valide à supprimer");
            }

            // Remove permissions from composite role
            var compositeEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{compositeRoleName}/composites";

            var request = new HttpRequestMessage(HttpMethod.Delete, compositeEndpoint)
            {
                Content = JsonContent.Create(permissionRoles)
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return (true, $"Permissions supprimées du rôle '{compositeRoleName}' avec succès");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la suppression des permissions : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la suppression des permissions : {ex.Message}");
        }
    }

    public async Task<(bool success, string message, List<RoleRepresentation> permissions)> GetCompositeRolePermissionsAsync(string compositeRoleName)
    {
        try
        {
            await GetAccessToken();

            var compositeEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{compositeRoleName}/composites";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.GetAsync(compositeEndpoint);

            if (response.IsSuccessStatusCode)
            {
                var permissions = await response.Content.ReadFromJsonAsync<List<RoleRepresentation>>();
                return (true, $"Permissions du rôle '{compositeRoleName}' récupérées avec succès", permissions);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return (false, $"Le rôle '{compositeRoleName}' n'existe pas", null);
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la récupération des permissions : {error}", null);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la récupération des permissions : {ex.Message}", null);
        }
    }

    public async Task<(bool success, string message)> DeleteRoleAsync(string roleName)
    {
        try
        {
            await GetAccessToken();

            var roleEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{roleName}";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.DeleteAsync(roleEndpoint);

            if (response.IsSuccessStatusCode)
            {
                return (true, $"Rôle '{roleName}' supprimé avec succès");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return (false, $"Le rôle '{roleName}' n'existe pas");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la suppression du rôle : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la suppression du rôle : {ex.Message}");
        }
    }

    public async Task<(bool success, string message, RoleRepresentation role)> GetRoleAsync(string roleName)
    {
        try
        {
            await GetAccessToken();

            var roleEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{roleName}";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.GetAsync(roleEndpoint);

            if (response.IsSuccessStatusCode)
            {
                var role = await response.Content.ReadFromJsonAsync<RoleRepresentation>();
                return (true, $"Rôle '{roleName}' récupéré avec succès", role);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return (false, $"Le rôle '{roleName}' n'existe pas", null);
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la récupération du rôle : {error}", null);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la récupération du rôle : {ex.Message}", null);
        }
    }

    public async Task<(bool success, string message, RoleWithPermissions roleDetails)> GetRoleWithPermissionsAsync(string roleName)
    {
        try
        {
            // Get the role details
            var roleResult = await GetRoleAsync(roleName);
            if (!roleResult.success)
            {
                return (false, roleResult.message, null);
            }

            var roleDetails = new RoleWithPermissions
            {
                Role = roleResult.role,
                Permissions = new List<RoleRepresentation>()
            };

            // If it's a composite role, get its permissions
            if (roleResult.role.Composite)
            {
                var permissionsResult = await GetCompositeRolePermissionsAsync(roleName);
                if (permissionsResult.success)
                {
                    roleDetails.Permissions = permissionsResult.permissions;
                }
            }

            return (true, $"Détails du rôle '{roleName}' récupérés avec succès", roleDetails);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la récupération des détails du rôle : {ex.Message}", null);
        }
    }

    public async Task<(bool success, string message, List<RoleRepresentation> roles)> GetAllRolesAsync()
    {
        try
        {
            await GetAccessToken();

            var rolesEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.GetAsync(rolesEndpoint);

            if (response.IsSuccessStatusCode)
            {
                var roles = await response.Content.ReadFromJsonAsync<List<RoleRepresentation>>();
                return (true, "Rôles récupérés avec succès", roles);
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la récupération des rôles : {error}", null);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la récupération des rôles : {ex.Message}", null);
        }
    }

    public async Task<(bool success, string message)> UpdateRoleAsync(string roleName, string newDescription)
    {
        try
        {
            await GetAccessToken();

            var roleEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{roleName}";

            var updatePayload = new
            {
                name = roleName,
                description = newDescription
            };

            var request = new HttpRequestMessage(HttpMethod.Put, roleEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            request.Content = JsonContent.Create(updatePayload);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return (true, $"Rôle '{roleName}' mis à jour avec succès");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return (false, $"Le rôle '{roleName}' n'existe pas");
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, $"Échec de la mise à jour du rôle : {error}");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la mise à jour du rôle : {ex.Message}");
        }
    }

    private async Task GetAccessToken()
    {
        var tokenEndpoint = $"{_settings.AuthServerUrl}/realms/{_settings.Realm}/protocol/openid-connect/token";

        var tokenRequest = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", _settings.ClientId },
            { "client_secret", _settings.ClientSecret }
        };

        var tokenResponse = await _httpClient.PostAsync(tokenEndpoint,
            new FormUrlEncodedContent(tokenRequest));

        if (tokenResponse.IsSuccessStatusCode)
        {
            var tokenContent = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>();
            _accessToken = tokenContent.AccessToken;
        }
        else
        {
            throw new Exception($"Failed to get access token: {tokenResponse.StatusCode}");
        }
    }


    private async Task<bool> AssignRoleToUserAsync(string userId, string roleName)
    {
        try
        {
            var roleRepresentation = await GetRoleRepresentationAsync(roleName);
            if (roleRepresentation == null)
            {
                return false;
            }

            var roleUrl = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}/role-mappings/realm";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.PostAsJsonAsync(roleUrl, new[] { roleRepresentation });

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private async Task<RoleRepresentation?> GetRoleRepresentationAsync(string roleName)
    {
        try
        {
            var rolesUrl = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles/{Uri.EscapeDataString(roleName)}";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.GetAsync(rolesUrl);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<RoleRepresentation>();
        }
        catch
        {
            return null;
        }
    }

    private async Task<List<RoleRepresentation>> GetUserRealmRolesAsync(string userId)
    {
        var roleUrl = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}/role-mappings/realm";

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _accessToken);

        var response = await _httpClient.GetAsync(roleUrl);
        if (!response.IsSuccessStatusCode)
        {
            return new List<RoleRepresentation>();
        }

        return await response.Content.ReadFromJsonAsync<List<RoleRepresentation>>() ?? new List<RoleRepresentation>();
    }

    private async Task<(bool success, string message)> UpdateUserRealmRolesAsync(string userId, string[]? desiredRoles)
    {
        desiredRoles ??= Array.Empty<string>();

        var currentRoles = await GetUserRealmRolesAsync(userId);
        var rolesToRemove = currentRoles
            .Where(r => !desiredRoles.Contains(r.Name, StringComparer.OrdinalIgnoreCase) && !IsSystemRole(r.Name))
            .ToList();

        if (rolesToRemove.Any())
        {
            var roleUrl = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}/role-mappings/realm";
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, roleUrl)
            {
                Content = JsonContent.Create(rolesToRemove)
            };

            var deleteResponse = await _httpClient.SendAsync(deleteRequest);
            if (!deleteResponse.IsSuccessStatusCode)
            {
                var error = await deleteResponse.Content.ReadAsStringAsync();
                return (false, $"Échec de la suppression des rôles : {error}");
            }
        }

        var rolesToAdd = new List<RoleRepresentation>();
        foreach (var roleName in desiredRoles)
        {
            if (currentRoles.Any(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var roleRepresentation = await GetRoleRepresentationAsync(roleName);
            if (roleRepresentation != null)
            {
                rolesToAdd.Add(roleRepresentation);
            }
        }

        if (rolesToAdd.Count > 0)
        {
            var roleUrl = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/users/{userId}/role-mappings/realm";
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            var addResponse = await _httpClient.PostAsJsonAsync(roleUrl, rolesToAdd);
            if (!addResponse.IsSuccessStatusCode)
            {
                var error = await addResponse.Content.ReadAsStringAsync();
                return (false, $"Échec de l'attribution des rôles : {error}");
            }
        }

        return (true, "Rôles mis à jour");
    }


    private async Task<Dictionary<string, RoleRepresentation>> GetRoleRepresentationsByNameAsync(IEnumerable<string> roleNames)
    {
        var normalizedRoleNames = roleNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (normalizedRoleNames.Length == 0)
        {
            return new Dictionary<string, RoleRepresentation>(StringComparer.OrdinalIgnoreCase);
        }

        var targetNames = new HashSet<string>(normalizedRoleNames, StringComparer.OrdinalIgnoreCase);
        var rolesEndpoint = $"{_settings.AuthServerUrl}/admin/realms/{_settings.Realm}/roles";

        var request = new HttpRequestMessage(HttpMethod.Get, rolesEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            return new Dictionary<string, RoleRepresentation>(StringComparer.OrdinalIgnoreCase);
        }

        var allRoles = await response.Content.ReadFromJsonAsync<List<RoleRepresentation>>() ?? new List<RoleRepresentation>();

        return allRoles
            .Where(role => role?.Name != null && targetNames.Contains(role.Name))
            .ToDictionary(role => role.Name, role => role, StringComparer.OrdinalIgnoreCase);
    }


    private static bool IsSystemRole(string roleName)
    {
        return roleName.StartsWith("default-roles", StringComparison.OrdinalIgnoreCase)
            || roleName.Equals("offline_access", StringComparison.OrdinalIgnoreCase);
    }

    private string GenerateTemporaryPassword()
    {
        return Guid.NewGuid().ToString("N").Substring(0, 8);
    }

    private string TranslateKeycloakError(string error, HttpStatusCode statusCode)
    {
        //if (statusCode == HttpStatusCode.Conflict)
        //    return "Un utilisateur avec ce nom existe déjà.";

        if (error.Contains("email"))
            return "Un utilisateur avec cet email existe déjà.";

        return "Une erreur est survenue lors de la création de l'utilisateur.";
    }

    public async Task<(bool success, string message)> CreateCompositeRoleWithPermissionsAsync(
       string roleName,
       string description,
       string[] permissionNames)
    {
        try
        {
            await GetAccessToken();

            // Step 1: Create the main composite role (or use existing one)
            var createRoleResult = await CreateRoleAsync(roleName, description, isComposite: true);
            bool roleAlreadyExisted = createRoleResult.message.Contains("existe déjà");

            if (!createRoleResult.success && !roleAlreadyExisted)
            {
                // Only fail if it's not a "role already exists" error
                return createRoleResult;
            }

            // Step 2: Associate permissions to the composite role
            // (permissions will be created automatically if they don't exist)
            var associationResult = await AddPermissionsToCompositeRoleAsync(roleName, permissionNames);
            if (!associationResult.success)
            {
                // Rollback: only delete the role if we just created it (not if it already existed)
                if (!roleAlreadyExisted)
                {
                    await DeleteRoleAsync(roleName);
                    return (false, $"Rôle créé mais échec de l'association des permissions : {associationResult.message}");
                }
                return (false, $"Échec de l'association des permissions : {associationResult.message}");
            }

            var successMessage = roleAlreadyExisted
                ? $"Rôle composite '{roleName}' existait déjà, permissions mises à jour avec succès ({permissionNames.Length} permission(s))"
                : $"Rôle composite '{roleName}' créé avec succès avec {permissionNames.Length} permission(s)";

            return (true, successMessage);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la création du rôle composite : {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> UpdateCompositeRoleAsync(
   string roleName,
   string newDescription,
   string[] newPermissionNames)
    {
        try
        {
            await GetAccessToken();

            var normalizedPermissions = newPermissionNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // Steps 1 & 2 in parallel: update description (when changed) + fetch current permissions
            var updateDescriptionTask = string.IsNullOrWhiteSpace(newDescription)
                ? Task.FromResult((success: true, message: "Description inchangée"))
                : UpdateRoleAsync(roleName, newDescription);
            var currentPermissionsTask = GetCompositeRolePermissionsAsync(roleName);

            await Task.WhenAll(updateDescriptionTask, currentPermissionsTask);

            var updateDescriptionResult = await updateDescriptionTask;
            if (!updateDescriptionResult.success)
            {
                return updateDescriptionResult;
            }

            var currentPermissionsResult = await currentPermissionsTask;
            if (!currentPermissionsResult.success)
            {
                return (false, $"Échec de la récupération des permissions actuelles : {currentPermissionsResult.message}");
            }

            var currentPermissions = currentPermissionsResult.permissions ?? new List<RoleRepresentation>();
            var currentPermissionNames = currentPermissions.Select(p => p.Name).ToArray();
            var comparer = StringComparer.OrdinalIgnoreCase;

            // Update only permission deltas instead of remove-all/add-all.
            var permissionsToRemove = currentPermissionNames.Except(normalizedPermissions, comparer).ToArray();
            var permissionsToAdd = normalizedPermissions.Except(currentPermissionNames, comparer).ToArray();

            if (permissionsToRemove.Length > 0)
            {
                var removeResult = await RemovePermissionsFromCompositeRoleAsync(roleName, permissionsToRemove);
                if (!removeResult.success)
                {
                    return (false, $"Échec de la suppression des permissions existantes : {removeResult.message}");
                }
            }

            if (permissionsToAdd.Length > 0)
            {
                var addResult = await AddPermissionsToCompositeRoleAsync(roleName, permissionsToAdd);
                if (!addResult.success)
                {
                    return (false, $"Échec de l'ajout des nouvelles permissions : {addResult.message}");
                }
            }

            return (true, $"Rôle composite '{roleName}' mis à jour avec succès ({permissionsToAdd.Length} ajout(s), {permissionsToRemove.Length} suppression(s))");
        }
        catch (Exception ex)
        {
            return (false, $"Erreur lors de la mise à jour du rôle composite : {ex.Message}");
        }
    }
}
