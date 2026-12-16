using System.Text.RegularExpressions;
using Nous.Domain.Common;

namespace Nous.Domain.Universities;

/// <summary>
/// Institución de educación superior administrada por un usuario con rol <c>University</c>.
/// Toda universidad nueva queda en <see cref="UniversityStatus.Pending"/> hasta que un administrador la verifica,
/// y solo las <see cref="UniversityStatus.Approved"/> son visibles al público.
/// </summary>
public sealed partial class University : Entity
{
    public const int NameMinLength = 3;
    public const int NameMaxLength = 200;
    public const int NitMaxLength = 14;
    public const int CityMaxLength = 100;
    public const int WebsiteMaxLength = 300;
    public const int ImageUrlMaxLength = 500;
    public const int DescriptionMaxLength = 600;

    // Constructor para EF Core: las universidades nuevas se crean con Register.
    private University()
    {
    }

    public Guid OwnerUserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Nit { get; private set; } = string.Empty;
    public UniversityType Type { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string? Website { get; private set; }
    public string? LogoUrl { get; private set; }
    public string? CoverImageUrl { get; private set; }
    public string? Description { get; private set; }
    public bool HighQualityAccreditation { get; private set; }
    public UniversityStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Regla de negocio: solo una universidad aprobada aparece en consultas públicas.</summary>
    public bool IsPubliclyVisible => Status == UniversityStatus.Approved;

    /// <summary>
    /// Registra una universidad nueva. Siempre queda en <see cref="UniversityStatus.Pending"/>
    /// y sin acreditación de alta calidad: ambos datos los confirma un administrador.
    /// </summary>
    /// <exception cref="DomainException">Si algún dato no cumple las reglas del registro.</exception>
    public static University Register(
        Guid ownerUserId,
        string name,
        string nit,
        UniversityType type,
        string city,
        string? website,
        string? description,
        DateTimeOffset createdAt)
    {
        if (ownerUserId == Guid.Empty)
        {
            throw new DomainException("university_owner_required", "La universidad debe tener un usuario responsable.");
        }

        if (!Enum.IsDefined(type))
        {
            throw new DomainException("university_type_invalid", "El tipo de universidad debe ser Publica o Privada.");
        }

        if (createdAt == default)
        {
            throw new DomainException("university_created_at_required", "La fecha de registro es obligatoria.");
        }

        return new University
        {
            OwnerUserId = ownerUserId,
            Name = ValidateName(name),
            Nit = ValidateNit(nit),
            Type = type,
            City = ValidateCity(city),
            Website = ValidateWebsite(website),
            Description = ValidateDescription(description),
            HighQualityAccreditation = false,
            Status = UniversityStatus.Pending,
            // PostgreSQL (timestamptz) solo acepta fechas en UTC.
            CreatedAt = createdAt.ToUniversalTime(),
        };
    }

    /// <summary>
    /// Deja el NIT en su forma canónica (sin espacios ni puntos) para comparar y evitar duplicados:
    /// <c>"890.101.681-9"</c> y <c>"890101681-9"</c> son el mismo NIT.
    /// </summary>
    public static string NormalizeNit(string? nit) =>
        string.IsNullOrWhiteSpace(nit)
            ? string.Empty
            : NitSeparatorsRegex().Replace(nit, string.Empty);

    private static string ValidateName(string? name)
    {
        var value = name?.Trim() ?? string.Empty;
        if (value.Length is < NameMinLength or > NameMaxLength)
        {
            throw new DomainException(
                "university_name_invalid",
                $"El nombre de la universidad debe tener entre {NameMinLength} y {NameMaxLength} caracteres.");
        }

        return value;
    }

    private static string ValidateNit(string? nit)
    {
        var value = NormalizeNit(nit);
        if (!NitFormatRegex().IsMatch(value))
        {
            throw new DomainException(
                "university_nit_invalid",
                "El NIT debe tener entre 7 y 12 dígitos y, opcionalmente, el dígito de verificación (ej. 890980040-1).");
        }

        return value;
    }

    private static string ValidateCity(string? city)
    {
        var value = city?.Trim() ?? string.Empty;
        if (value.Length == 0)
        {
            throw new DomainException("university_city_required", "La ciudad de la universidad es obligatoria.");
        }

        if (value.Length > CityMaxLength)
        {
            throw new DomainException(
                "university_city_invalid",
                $"La ciudad no puede superar {CityMaxLength} caracteres.");
        }

        return value;
    }

    private static string? ValidateWebsite(string? website)
    {
        if (string.IsNullOrWhiteSpace(website))
        {
            return null;
        }

        var value = website.Trim();
        var isHttpUrl = Uri.TryCreate(value, UriKind.Absolute, out var uri)
                        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);
        if (!isHttpUrl || value.Length > WebsiteMaxLength)
        {
            throw new DomainException(
                "university_website_invalid",
                "El sitio web debe ser una URL válida que empiece por https:// o http://.");
        }

        return value;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var value = description.Trim();
        if (value.Length > DescriptionMaxLength)
        {
            throw new DomainException(
                "university_description_too_long",
                $"La descripción no puede superar {DescriptionMaxLength} caracteres.");
        }

        return value;
    }

    // 7 a 12 dígitos y, opcionalmente, guion + dígito de verificación (mismo formato que valida nous-web).
    [GeneratedRegex(@"^\d{7,12}(-\d)?$", RegexOptions.CultureInvariant)]
    private static partial Regex NitFormatRegex();

    [GeneratedRegex(@"[\s.]", RegexOptions.CultureInvariant)]
    private static partial Regex NitSeparatorsRegex();
}
