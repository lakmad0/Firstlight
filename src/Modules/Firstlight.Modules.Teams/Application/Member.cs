using System.Text.Json.Serialization;
using Firstlight.Modules.Teams.Domain;

namespace Firstlight.Modules.Teams.Application;

internal sealed record Member(
    string Name,
    string Team,
    [property: JsonConverter(typeof(JsonStringEnumConverter<Role>))] Role Role);
