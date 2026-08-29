// aliases keep the signatures readable
using AddressResult = ValidationResult<ValidAddress, AddressError>;
using BoroughResult = ValidationResult<int?, BoroughError>;
using DobResult = ValidationResult<System.DateTime, DobError>;
using Line1Result = ValidationResult<string, Line1Error>;
using NameResult = ValidationResult<string, NameError>;
using PersonResult = ValidationResult<ValidPerson, PersonError>;
using PostcodeResult = ValidationResult<string, PostcodeError>;

public static class Validators 
{
    public static NameResult ValidateName(string? name) {
        if(name is null) return NameResult.Failure(NameError.Required);
        if(name.Length > 50) return NameResult.Failure(NameError.ToLong);
        return NameResult.Success(name);
    }

    public static DobResult ValidateDob(DateTime? Dob)
    {
        if(Dob is null) return DobResult.Failure(DobError.Required);
        if(Dob > DateTime.Now) return DobResult.Failure(DobError.InFuture);
        if(Dob < new DateTime(1905, 1, 1)) return DobResult.Failure(DobError.Before1905);
        return DobResult.Success((DateTime)Dob);
    }

    public static Line1Result ValidateLine1(string? line1) {
        if(line1 is null) return Line1Result.Failure(Line1Error.Required);
        return Line1Result.Success(line1);
    }

    public static PostcodeResult ValidatePostcode(string? postcode) {
        if(postcode is null) return PostcodeResult.Failure(PostcodeError.Required);
        if(postcode.Length > 8) return PostcodeResult.Failure(PostcodeError.ToLong);
        return PostcodeResult.Success(postcode);
    }

    public static BoroughResult ValidateBorough(int? borough) {
        if(borough is not null && (borough < 1 || borough > 32)) return BoroughResult.Failure(BoroughError.OutOfRange);
        return BoroughResult.Success(borough);
    }

    // address is a complex type in its own right, validated without knowing anything about person
    public static AddressResult ValidateAddress(AddressInput input)
    {
        return ValidateLine1(input.Line1).MapError(e => (AddressError)new AddressError.Line1(e)).Combine(
            ValidatePostcode(input.Postcode).MapError(e => (AddressError)new AddressError.Postcode(e)),
            ValidateBorough(input.Borough).MapError(e => (AddressError)new AddressError.Borough(e)),
            (line1, postcode, borough) => new ValidAddress(line1, postcode, borough));
    }

    // whether an address is required is person's business, not the address routine's
    public static AddressResult ValidateRequiredAddress(AddressInput? input)
    {
        if(input is null) return AddressResult.Failure(new AddressError.Missing());
        return ValidateAddress(input);
    }

    // each routine reports in its own error type, maperror lifts them all into personerror
    public static PersonResult ValidatePerson(PersonInput input) 
    {
        return ValidateName(input.Name).MapError(e => (PersonError)new PersonError.Name(e)).Combine(
            ValidateDob(input.Dob).MapError(e => (PersonError)new PersonError.Dob(e)),
            ValidateRequiredAddress(input.Address).MapError(e => (PersonError)new PersonError.Address(e)),
            (name, dob, address) => new ValidPerson(name, dob, address));
    }
}
