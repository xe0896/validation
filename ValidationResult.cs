// t is the converted value, e is a single validation error
public abstract record ValidationResult<T, E> {
    // private ctor keeps the union closed: ok and error are the only cases there can ever be
    private ValidationResult() {}
    public sealed record Ok(T Value) : ValidationResult<T, E>;
    public sealed record Error(IReadOnlyList<E> Errors) : ValidationResult<T, E>;

    public static ValidationResult<T, E> Success(T value) => new Ok(value);
    // params so a single error doesn't need an array at the call site
    public static ValidationResult<T, E> Failure(params E[] errors) => new Error(errors);

    // swaps the error type, which is how a routine's own errors get lifted into a parent's
    public ValidationResult<T, E2> MapError<E2>(Func<E, E2> f)
    {
        if (this is Ok ok) return new ValidationResult<T, E2>.Ok(ok.Value);
        var errors = ((Error)this).Errors.Select(f).ToList();
        return new ValidationResult<T, E2>.Error(errors);
    }

    // runs every result regardless, so the caller sees all the errors at once rather than the first
    public ValidationResult<TOut, E> Combine<T2, T3, TOut>(
        ValidationResult<T2, E> b,
        ValidationResult<T3, E> c,
        Func<T, T2, T3, TOut> build)
    {
        // all ok, so the output can be built
        if (this is Ok okA &&
            b is ValidationResult<T2, E>.Ok okB &&
            c is ValidationResult<T3, E>.Ok okC)
        {
            return new ValidationResult<TOut, E>.Ok(build(okA.Value, okB.Value, okC.Value));
        }

        // otherwise gather every error that was found
        var errors = new List<E>();
        if (this is Error errA) errors.AddRange(errA.Errors);
        if (b is ValidationResult<T2, E>.Error errB) errors.AddRange(errB.Errors);
        if (c is ValidationResult<T3, E>.Error errC) errors.AddRange(errC.Errors);
        return new ValidationResult<TOut, E>.Error(errors);
    }
}

