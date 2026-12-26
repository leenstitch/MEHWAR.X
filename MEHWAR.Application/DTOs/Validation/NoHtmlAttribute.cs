using System.ComponentModel.DataAnnotations;

namespace MEHWAR.Application.Validation;

// Defense in depth against stored XSS / HTML injection.
// The frontend must still encode output (React does, unless dangerouslySetInnerHTML is used).
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NoHtmlAttribute : ValidationAttribute
{
    public NoHtmlAttribute() : base("الحقل يحتوي على رموز غير مسموحة") { }

    public override bool IsValid(object? value)
        => value is not string s ||
           !s.Any(c => c is '<' or '>' || (char.IsControl(c) && c is not ('\r' or '\n' or '\t')));
}
