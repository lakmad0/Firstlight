using Firstlight.Modules.Knowledge.Domain;
using Firstlight.Tests.Shared;

namespace Firstlight.Modules.Knowledge.Tests.Architecture;

public class LayerDependencyTests
{
    private const string Root = "Firstlight.Modules.Knowledge";
    private const string DomainNamespace = Root + ".Domain";
    private const string ApplicationNamespace = Root + ".Application";

    private static readonly ModuleLayers Layers = new(typeof(Document).Assembly);

    [Fact]
    public void Should_ReferenceOnlySystemAndItself_When_InDomain()
    {
        var violations = Layers.Violations(
            DomainNamespace,
            ns => !(ns == "System" || ns.StartsWith("System.") || ModuleLayers.IsIn(ns, DomainNamespace)));

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Npgsql")]
    [InlineData("Microsoft.AspNetCore")]
    [InlineData(Root + ".Infrastructure")]
    [InlineData(Root + ".Api")]
    public void Should_NotReference_When_InApplication(string forbidden)
    {
        var violations = Layers.Violations(ApplicationNamespace, ns => ModuleLayers.IsIn(ns, forbidden));

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData(DomainNamespace)]
    [InlineData(ApplicationNamespace)]
    public void Should_FindTypesToCheck_When_ScanningLayer(string layer)
    {
        Assert.NotEmpty(Layers.TypesIn(layer));
    }

    [Fact]
    public void Should_UseOnlyContracts_When_CallingOtherModules()
    {
        Assert.Empty(Layers.OtherModulesUsedDirectly());
    }
}
