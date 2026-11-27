using System.ComponentModel.DataAnnotations;

namespace Library.MVC.Validation;

/// <summary>
/// Accepts ISBN-10 or ISBN-13, with or without dashes/spaces.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class IsbnAttribute : ValidationAttribute
{
    public IsbnAttribute()
    {
        ErrorMessage = "Enter a valid ISBN-10 or ISBN-13 (10 or 13 digits).";
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true; // optional field — [Required] handles emptiness

        var raw = value.ToString();
        if (string.IsNullOrWhiteSpace(raw))
            return true;

        var digits = new string(raw.Where(char.IsDigit).ToArray());

        if (raw.Any(c => !char.IsDigit(c) && c != '-' && c != ' '))
            return false;

        return digits.Length switch
        {
            10 => IsValidIsbn10(digits),
            13 => IsValidIsbn13(digits),
            _ => false
        };
    }

    private static bool IsValidIsbn10(string isbn)
    {
        var sum = 0;
        for (var i = 0; i < 10; i++)
        {
            var c = isbn[i];
            if (i == 9 && c == 'X')
                sum += 10;
            else if (char.IsDigit(c))
                sum += (c - '0') * (10 - i);
            else
                return false;
        }

        return sum % 11 == 0;
    }

    private static bool IsValidIsbn13(string isbn)
    {
        if (!isbn.StartsWith("978") && !isbn.StartsWith("979"))
            return false;

        var sum = 0;
        for (var i = 0; i < 12; i++)
            sum += (isbn[i] - '0') * (i % 2 == 0 ? 1 : 3);

        var check = (10 - sum % 10) % 10;
        return check == isbn[12] - '0';
    }
}
