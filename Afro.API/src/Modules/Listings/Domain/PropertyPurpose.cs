using Afro.API.src.Infrastructure.Migrations;
using Afro.API.src.Modules.Listings.Properties;

namespace Afro.API.src.Modules.Listings.Domain;

public sealed class PropertyPurpose
{
    public Guid Id { get; private set; }
    public string Code { get; set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public int DisplayOrder { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public PropertyPurpose() { }

    public static PropertyPurpose Create(string code, string name, string? description, int displayOrder)
    {
        var now = DateTime.UtcNow;

        return new PropertyPurpose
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
            throw new InvalidOperationException("Property purpose is already active");
        }

        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException("Property purpose is already inactive");
        }

        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    internal static PropertyPurpose CreateSeed(
        Guid id,
        string code,
        string name,
        string? description,
        int displayOrder
    )
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        return new PropertyPurpose
        {
            Id = id,
            Code = code,
            Name = name,
            Description = description,
            IsActive = true,
            DisplayOrder = displayOrder,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        };
    }




}
