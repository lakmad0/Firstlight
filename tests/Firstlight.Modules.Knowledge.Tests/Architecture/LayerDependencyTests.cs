using System.Reflection;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Tests.Architecture;

public class LayerDependencyTests
{
    private const string Root = "Firstlight.Modules.Knowledge";
    private const string DomainNamespace = Root + ".Domain";
    private const string ApplicationNamespace = Root + ".Application";

    private const BindingFlags Declared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly Assembly Module = typeof(Document).Assembly;

    [Fact]
    public void Should_ReferenceOnlySystemAndItself_When_InDomain()
    {
        var violations = Violations(DomainNamespace, ns => !(ns == "System" || ns.StartsWith("System.") || IsIn(ns, DomainNamespace)));

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Npgsql")]
    [InlineData("Microsoft.AspNetCore")]
    [InlineData(Root + ".Infrastructure")]
    public void Should_NotReference_When_InApplication(string forbidden)
    {
        var violations = Violations(ApplicationNamespace, ns => IsIn(ns, forbidden));

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData(DomainNamespace)]
    [InlineData(ApplicationNamespace)]
    public void Should_FindTypesToCheck_When_ScanningLayer(string layer)
    {
        Assert.NotEmpty(TypesIn(layer));
    }

    private static List<string> Violations(string layer, Func<string, bool> isForbidden) =>
        TypesIn(layer)
            .SelectMany(type => ReferencedTypes(type).Select(referenced => (type, referenced)))
            .Where(pair => isForbidden(pair.referenced.Namespace ?? ""))
            .Select(pair => $"{pair.type.FullName} -> {pair.referenced.FullName}")
            .Distinct()
            .Order()
            .ToList();

    private static IEnumerable<Type> TypesIn(string layer) =>
        Module.GetTypes().Where(t => IsIn(t.Namespace ?? "", layer));

    private static bool IsIn(string ns, string layer) => ns == layer || ns.StartsWith(layer + ".");

    private static IEnumerable<Type> ReferencedTypes(Type type)
    {
        var direct = new List<Type>();
        if (type.BaseType is { } baseType)
        {
            direct.Add(baseType);
        }

        direct.AddRange(type.GetInterfaces());
        direct.AddRange(type.CustomAttributes.Select(a => a.AttributeType));

        foreach (var member in type.GetMembers(Declared))
        {
            direct.AddRange(member.CustomAttributes.Select(a => a.AttributeType));
            switch (member)
            {
                case FieldInfo field:
                    direct.Add(field.FieldType);
                    break;
                case PropertyInfo property:
                    direct.Add(property.PropertyType);
                    break;
                case EventInfo @event when @event.EventHandlerType is { } handler:
                    direct.Add(handler);
                    break;
                case MethodBase method:
                    if (method is MethodInfo info)
                    {
                        direct.Add(info.ReturnType);
                    }

                    foreach (var parameter in method.GetParameters())
                    {
                        direct.Add(parameter.ParameterType);
                        direct.AddRange(parameter.CustomAttributes.Select(a => a.AttributeType));
                    }

                    break;
            }
        }

        return direct.SelectMany(Expand);
    }

    private static IEnumerable<Type> Expand(Type type)
    {
        if (type.HasElementType && type.GetElementType() is { } element)
        {
            return Expand(element);
        }

        if (type.IsGenericParameter)
        {
            return [];
        }

        return type.IsGenericType
            ? type.GetGenericArguments().SelectMany(Expand).Prepend(type.GetGenericTypeDefinition())
            : [type];
    }
}
