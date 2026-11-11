using System.ComponentModel.DataAnnotations;
using Afro.API.src.Modules.Listings.Properties;

namespace Afro.API.src.Modules.Listings.Domain;
public sealed class PropertyType
{
    public Guid Id { get; private set; }
    public string  Code  { get; set; } = null!;
    public string  Name  { get; set; } = null!;
    public string? Description  { get; set; }
    public bool IsActive { get; set; } 
    public int  DisplayOrder { get; set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private PropertyType() { }

    public static PropertyType Create(string code, string name, string? description, int displayOrder)
    {
        var now = DateTime.UtcNow;

        return new PropertyType
        {
            Id = Guid.NewGuid(),
            Code = code.NormalizeCode(),
            Name = name.NormalizeName(),
            Description = description?.NormalizeDescription(),
            IsActive = true,
            DisplayOrder = displayOrder,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void Update(string code, string name, string? description, int displayOrder)
    {
        Code = code.NormalizeCode();
        Name = name.NormalizeName();
        Description = description?.NormalizeDescription();
        DisplayOrder = displayOrder;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
        {
            throw new InvalidOperationException("Property type is already active.");
        }

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("Property type if already inactive");
        }

        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }


    internal static PropertyType CreateSeed(
        Guid id,
        string code,
        string name, 
        string? description,
        int displayOrder
    )
    {
        var now = new DateTime(2026, 1,1,0,0,0,0, DateTimeKind.Utc);

        return new PropertyType
        {
            Id = id,
            Code = code,
            Name = name,
            Description = description,
            IsActive = true,
            DisplayOrder = displayOrder,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }


    
    

}
