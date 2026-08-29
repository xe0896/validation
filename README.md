# Validation

Small library for validating input and converting it into a stricter type.

Input from a client has everything optional because that's the easy thing to bind to. You
then have to check it and turn it into a type where the mandatory stuff is actually
mandatory, and if it's wrong you want all the problems back rather than just the first one.

```
dotnet run
```

.NET 8. `Program.cs` runs some example inputs through it and prints what comes back

## `ValidationResult<T, E>`

`T` is what you get on success, `E` is whatever describes one failure. Two cases, `Ok` with
the value and `Error` with a list of them. The ctor is private so nothing else can ever be a case,
so pattern matching on it is safe.

`E` is generic so the consumer decides how failures get described, I used enums and a union
per object but strings would be fine

## Combining

Every property gets a routine and then they get combined

```csharp
ValidateName(input.Name).Combine(
    ValidateDob(input.Dob),
    ValidateRequiredAddress(input.Address),
    (name, dob, address) => new ValidPerson(name, dob, address));
```

They all run even if one of them already failed. If they all pass the lambda builds the
object, otherwise you get one `Error` back with every failure in it.

Routines report in their own error type, `ValidateName` returns `NameError` and has no idea
`Person` exists so anything with a name can use it. `MapError` converts the error type, which
is how the parent pulls the child's failures into its own union

```csharp
ValidateName(input.Name).MapError(e => (PersonError)new PersonError.Name(e))
```

Nested objects work the same way. `Address` has its own routine over `AddressError`, `Person`
reuses it and lifts, so you end up with `Address { Err = Postcode { Err = ToLong } }` and can
still tell what went wrong. Whether an address is required is `Person`'s problem and not the
address routine's, so that's a separate check and `ValidateAddress` still works on its own,
last line of `Program.cs` does exactly that

Optional fields show up three different ways. `Dob` is a mandatory value type so `DateTime?`
becomes `DateTime`, `Line1` is a mandatory reference type so `string?` becomes `string`,
`Borough` is genuinely optional so leaving it out is fine but a bad value isn't, and it stays
`int?` on the output

## Files

`ValidationResult.cs` is the library and doesn't know `Person` exists. `Domain.cs` has the
input, output and error types. `Validators.cs` is the rules, which is the part a consumer of
the library writes. `Program.cs` is the example
