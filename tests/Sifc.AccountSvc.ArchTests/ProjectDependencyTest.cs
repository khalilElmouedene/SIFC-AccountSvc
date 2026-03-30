namespace Sifc.AccountSvc.ArchTests;

public class ProjectDependencyTest
{
    private const string _applicationProjectName = "Sifc.AccountSvc.Application";
    private const string _infrastructureProjectName = "Sifc.AccountSvc.Infrastructure";
    private const string _apiProjectName = "Sifc.AccountSvc.Api";

    [Fact]
    public void Domain_Should_Not_HaveDependecyWithOtherProjects()
    {
        //Arrange
        var assembly = typeof(DomainServicesCollectionExtensions).Assembly;

        var othersProjects = new[]
        {
            _applicationProjectName,
            _infrastructureProjectName,
            _apiProjectName
        };

        //Action
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(othersProjects)
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_Should_Not_HaveDependecyWithOtherProjects()
    {
        //Arrange
        var assembly = typeof(ApplicationServiceCollectionExtensions).Assembly;

        var othersProjects = new[]
        {
            _infrastructureProjectName,
            _apiProjectName
        };

        //Action
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(othersProjects)
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Infrastructure_Should_Not_HaveDependecyWithOtherProjects()
    {
        //Arrange
        var assembly = typeof(InfrastructureServiceCollectionExtensions).Assembly;

        var othersProjects = new[]
        {
            _apiProjectName
        };

        //Action
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(othersProjects)
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful);
    }
}