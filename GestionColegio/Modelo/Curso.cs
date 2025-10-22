using System;
using System.Collections.Generic;

namespace GestionColegio.Modelo;

public partial class Curso
{
    public int Id { get; set; }

    public string NombreCurso { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Matriculacion> Matriculaciones { get; set; } = new List<Matriculacion>();
}
