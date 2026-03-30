using Sifc.Domain;
using System.Reflection;

internal class ApplicationDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentUserService _currentUserService;
    public ApplicationDbContext(
      DbContextOptions<ApplicationDbContext> options,
      ICurrentUserService currentUserService)
      : base(options)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
        var username = _currentUserService.UserName;

        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedBy = username;
                    entry.Entity.Created = DateTimeOffset.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.LastModifiedBy = username;
                    entry.Entity.LastModified = DateTimeOffset.UtcNow;
                    break;
            }
        }

        try
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            return result;
        }
        catch (DbUpdateException dbEx)
        {
            // Log the inner exception details
            var innerException = dbEx.InnerException?.Message ?? dbEx.Message;
            throw new Exception("Erreur lors de la sauvegarde des modifications de l'entité. Détails : " + innerException, dbEx);
        }
        catch (Exception ex)
        {
            // Log the exception
            throw new Exception("Une erreur inattendue s'est produite.", ex);
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
