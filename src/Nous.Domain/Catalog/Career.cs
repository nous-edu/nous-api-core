using System.Text.RegularExpressions;
using Nous.Domain.Common;

namespace Nous.Domain.Catalog;

/// <summary>Carrera del catálogo (ej. "Ingeniería de Sistemas"). Se ofrece como programas en las universidades.</summary>
public partial class Career : Entity
{
    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string KnowledgeArea { get; private set; } = null!;
    public string RiasecCodes { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string GraduateProfile { get; private set; } = null!;
    public string JobField { get; private set; } = null!;

    private Career() { } // Para EF Core

    public Career(
        string name,
        string slug,
        string knowledgeArea,
        string riasecCodes,
        string description,
        string graduateProfile,
        string jobField)
    {
        Update(name, slug, knowledgeArea, riasecCodes, description, graduateProfile, jobField);
    }

    public void Update(
        string name,
        string slug,
        string knowledgeArea,
        string riasecCodes,
        string description,
        string graduateProfile,
        string jobField)
    {
        Name = Required(name, "career_name_required", "La carrera necesita un nombre");
        KnowledgeArea = Required(knowledgeArea, "career_area_required", "La carrera necesita un área de conocimiento");
        Description = Required(description, "career_description_required", "La carrera necesita una descripción");
        GraduateProfile = Required(graduateProfile, "career_profile_required", "La carrera necesita un perfil del egresado");
        JobField = Required(jobField, "career_job_field_required", "La carrera necesita un campo laboral");

        slug = slug?.Trim() ?? string.Empty;
        if (!SlugPattern().IsMatch(slug))
            throw new DomainException("career_slug_invalid", "El slug solo usa minúsculas, números y guiones (ej. ingenieria-de-sistemas)");
        Slug = slug;

        riasecCodes = riasecCodes?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!RiasecPattern().IsMatch(riasecCodes))
            throw new DomainException("career_riasec_invalid", "Los códigos RIASEC son de 1 a 3 letras entre R, I, A, S, E y C (ej. IR)");
        RiasecCodes = riasecCodes;
    }

    private static string Required(string value, string code, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new DomainException(code, message) : value.Trim();

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();

    [GeneratedRegex("^[RIASEC]{1,3}$")]
    private static partial Regex RiasecPattern();
}
