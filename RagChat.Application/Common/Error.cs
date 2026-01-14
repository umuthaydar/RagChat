namespace RagChat.Application.Common;

public sealed record Error(
    string Code,
    string Message,
    IReadOnlyDictionary<string, string>? Fields = null)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");

    public static Error NotFound(string entityName, object key) =>
        new($"{entityName}.NotFound", $"Entity '{entityName}' with key '{key}' was not found.");

    public static Error Validation(string message, Dictionary<string, string>? fields = null) =>
        new("Validation.Error", message, fields);

    public static Error Conflict(string entityName, string reason) =>
        new($"{entityName}.Conflict", reason);

    public static Error Unauthorized(string message = "Unauthorized access.") =>
        new("Auth.Unauthorized", message);

    public static Error Forbidden(string message = "Access forbidden.") =>
        new("Auth.Forbidden", message);

    public static Error General(string code, string message) =>
        new(code, message);


    public static implicit operator string(Error error) => error.Message;

    public override string ToString() =>
        string.IsNullOrEmpty(Code) ? Message : $"{Code}: {Message}";
}
