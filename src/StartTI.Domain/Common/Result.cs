using System.Diagnostics.CodeAnalysis;

namespace StartTI.Domain.Common;

/// <summary>Resultado de uma operação que pode falhar com um <see cref="Error"/> de negócio.</summary>
public class Result
{
    protected Result(Error? error) => Error = error;

    public Error? Error { get; }

    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public static Result Success() => new(null);

    public static Result Failure(Error error) => new(error);

    public static implicit operator Result(Error error) => Failure(error);
}

public sealed class Result<T> : Result
{
    private readonly T? value;

    private Result(T? value, Error? error) : base(error) => this.value = value;

    public T Value => IsSuccess ? value! : throw new InvalidOperationException("Resultado com erro não tem valor.");

    public static Result<T> Success(T value) => new(value, null);

    public static new Result<T> Failure(Error error) => new(default, error);

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure(error);
}
