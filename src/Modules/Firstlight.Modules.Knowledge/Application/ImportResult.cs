namespace Firstlight.Modules.Knowledge.Application;

public sealed record ImportResult(int Added, int Updated, int Removed, int Unchanged);
