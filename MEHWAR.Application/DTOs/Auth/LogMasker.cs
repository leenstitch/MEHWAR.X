namespace MEHWAR.Application.Common;

public static class LogMasker
{
    // a***@uni.edu   |   059*****56   |   ***
    public static string MaskIdentifier(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "***";

        value = value.Trim();

        var at = value.IndexOf('@');
        if (at > 0)
        {
            return value[0] + new string('*', Math.Min(at - 1, 5)) + value[at..];
        }

        if (value.Length <= 4)
            return new string('*', value.Length);

        return value[..3] + new string('*', value.Length - 5) + value[^2..];
    }
}