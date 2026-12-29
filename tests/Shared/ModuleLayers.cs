using System.Reflection;

namespace Firstlight.Tests.Shared;

internal sealed class ModuleLayers(Assembly module)
{
    private const BindingFlags Declared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    public IEnumerable<string> OtherModulesUsedDirectly() =>
        module.GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .Where(name => name.StartsWith("Firstlight.") && !name.EndsWith(".Contracts"));

    public List<string> Violations(string layer, Func<string, bool> isForbidden) =>
        TypesIn(layer)
            .SelectMany(type => ReferencedTypes(type).Select(referenced => (type, referenced)))
            .Where(pair => isForbidden(pair.referenced.Namespace ?? ""))
            .Select(pair => $"{pair.type.FullName} -> {pair.referenced.FullName}")
            .Distinct()
            .Order()
            .ToList();

    public IEnumerable<Type> TypesIn(string layer) =>
        module.GetTypes().Where(t => IsIn(t.Namespace ?? "", layer));

    public static bool IsIn(string ns, string layer) => ns == layer || ns.StartsWith(layer + ".");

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
