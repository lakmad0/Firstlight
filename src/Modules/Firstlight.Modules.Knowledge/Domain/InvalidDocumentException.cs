namespace Firstlight.Modules.Knowledge.Domain;

public sealed class InvalidDocumentException(string message) : Exception(message);
