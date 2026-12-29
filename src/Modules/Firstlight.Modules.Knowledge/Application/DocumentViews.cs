using System.Text.Json.Serialization;
using Firstlight.Modules.Knowledge.Domain;

namespace Firstlight.Modules.Knowledge.Application;

internal sealed record DocumentSummary(
    string Code,
    [property: JsonConverter(typeof(JsonStringEnumConverter<DocumentKind>))] DocumentKind Kind,
    string Service,
    string Title,
    DateOnly Date);

internal sealed record DocumentDetails(
    string Code,
    [property: JsonConverter(typeof(JsonStringEnumConverter<DocumentKind>))] DocumentKind Kind,
    string Service,
    string Title,
    DateOnly Date,
    string Body);
