class Program
{
    static void Main()
    {
        var address = new AddressInput("221B Baker Street", "NW1 6XE", 12);

        Test(new PersonInput("Sanim", new DateTime(2000, 1, 1), address)); // everything valid
        Test(new PersonInput(null, new DateTime(2050, 1, 1), address)); // errors from different properties are reported together
        Test(new PersonInput(new string('x', 60), null, address)); // errors from different properties are reported together
        Test(new PersonInput("Sanim", new DateTime(1800, 1, 1), address)); // one property fails, the rest still convert
        Test(new PersonInput("Sanim", new DateTime(2000, 1, 1), null)); // the whole child object is missing
        Test(new PersonInput("Sanim", new DateTime(2000, 1, 1), new AddressInput(null, "TOOLONGPOSTCODE", 99))); // failures inside the child object keep their own meaning
        Test(new PersonInput(null, null, new AddressInput(null, null, null))); // errors from both levels in one pass

        Print(Validators.ValidateAddress(new AddressInput(null, null, 99))); // the address routine is reusable on its own, no person involved
    }

    static void Test(PersonInput input)
    {
        Print(Validators.ValidatePerson(input));
    }

    static void Print<T, E>(ValidationResult<T, E> result)
    {
        switch (result)
        {
            case ValidationResult<T, E>.Ok ok:
                Console.WriteLine($"Correct: {ok.Value}");
                break;
            case ValidationResult<T, E>.Error err:
                Console.WriteLine($"Error: {string.Join(", ", err.Errors)}");
                break;
        }
    }
}
