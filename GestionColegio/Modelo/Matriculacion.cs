using System;
using System.Collections.Generic;

namespace GestionColegio.Modelo;

public partial class Matriculacion
{
    public int EstudianteId { get; set; }

    public int CursoId { get; set; }

    public DateTime? FechaMatriculacion { get; set; }

    public virtual Curso Curso { get; set; } = null!;

    public virtual Estudiante Estudiante { get; set; } = null!;
}
