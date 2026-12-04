namespace HesiasTest.Services;

public static class AgeCalculator
{
    public const int MinimumAge = 13;

    public static int AgeAt(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
