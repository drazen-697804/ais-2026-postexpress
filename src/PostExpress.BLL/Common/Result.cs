namespace PostExpress.BLL.Common;

/// <summary>
/// Rezultat operacije u BLL-u: uspeh ili poruka o gresci koju UI prikazuje korisniku.
/// </summary>
public class Result
{
    public bool Success { get; init; }
    public string Error { get; init; } = string.Empty;

    public static Result Ok() => new() { Success = true };
    public static Result Fail(string error) => new() { Success = false, Error = error };

    public static Result<T> Ok<T>(T value) => new() { Success = true, Value = value };
    public static Result<T> Fail<T>(string error) => new() { Success = false, Error = error };
}

public class Result<T> : Result
{
    public T? Value { get; init; }
}
