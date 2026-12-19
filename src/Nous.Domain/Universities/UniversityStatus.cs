namespace Nous.Domain.Universities;

/// <summary>
/// Estado de verificación de una universidad. Los nombres son el texto exacto del contrato
/// (<c>Pending</c>, <c>Approved</c>, <c>Rejected</c>) y así se guardan en la base.
/// </summary>
public enum UniversityStatus
{
    /// <summary>Registrada y a la espera de que un administrador la verifique.</summary>
    Pending,

    /// <summary>Verificada: es la única que aparece en las consultas públicas.</summary>
    Approved,

    /// <summary>Un administrador rechazó la verificación.</summary>
    Rejected,
}
