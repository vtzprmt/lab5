using System;
using System.Text.RegularExpressions;

public class Validator
{
    // Код написан с помощью AI для проекта vtzprmt
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }
}
