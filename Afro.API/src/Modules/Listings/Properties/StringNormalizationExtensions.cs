namespace Afro.API.src.Modules.Listings.Properties;

public static class StringNormalizationExtensions
{
    public static string NormalizeCode(this string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        
        return code.Trim().ToUpperInvariant();
    }
    public static string NormalizeName(this string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        
        return name.Trim();
    }
    public static string? NormalizeDescription(this string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }


}
