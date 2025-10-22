using System;
using System.Collections.Generic;

namespace GestionColegio.Modelo;

public partial class Estudiante
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public int Edad { get; set; }

    public virtual ICollection<Matriculacion> Matriculaciones { get; set; } = new List<Matriculacion>();
}
