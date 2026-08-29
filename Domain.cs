// input types: every field optional, this is the shape that binds from the client
public record AddressInput(string? Line1, string? Postcode, int? Borough);
public record PersonInput(string? Name, DateTime? Dob, AddressInput? Address);

// output types: mandatory fields are mandatory, optional ones stay optional
public record ValidAddress(string Line1, string Postcode, int? Borough);
public record ValidPerson(string Name, DateTime Dob, ValidAddress Address);

// one error type per field, then a union per object
public enum NameError { Required, ToLong }
public enum DobError  { Required, InFuture, Before1905 }
public enum Line1Error { Required }
public enum PostcodeError { Required, ToLong }
public enum BoroughError { OutOfRange }

public abstract record AddressError
{
    private AddressError() { }
    public sealed record Missing : AddressError;
    public sealed record Line1(Line1Error Err) : AddressError;
    public sealed record Postcode(PostcodeError Err) : AddressError;
    public sealed record Borough(BoroughError Err) : AddressError;
}

public abstract record PersonError
{
    private PersonError() { }
    public sealed record Name(NameError Err) : PersonError;
    public sealed record Dob(DobError Err) : PersonError;
    public sealed record Address(AddressError Err) : PersonError;
}
