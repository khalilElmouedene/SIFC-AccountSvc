using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.AccountSvc.Application.Features.Roles.CreateRole;
public record CreateRoleCommand(
    string Intitule,
    string[] Groupe,
    string Portee,
    string Workflow,
    string TypedActeur,
    string[] Permissions) : ICommand<Guid>;

internal class CreateRoleCommandHandler(
    IRoleRepository roleRepository,
    IKeycloakService keycloakService) : IRequestHandler<CreateRoleCommand, Guid>
{
    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var roleCode = request.Intitule.ToUpperInvariant().Replace(" ", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);

        var role = Role.Create(
            RoleId.New(),
            request.Intitule,
            request.Groupe,
            roleCode,
            string.Empty,
            Portee.FromValue(request.Portee),
            request.Workflow,
            TypedActeur.FromValue(request.TypedActeur),
            request.Permissions,
            roleRepository);

        await roleRepository.AddAsync(role, cancellationToken);

        var (success, message) = await keycloakService.CreateCompositeRoleWithPermissionsAsync(
           roleCode,
           string.Empty,
           request.Permissions);

        // If role already exists, that's fine, we don't throw an error
        if (!success && !message.Contains("existe déjà"))
        {
            throw new InvalidOperationException($"Failed to create role in Keycloak: {message}");
        }



        return role.Id.Value;
    }
}
