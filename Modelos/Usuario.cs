using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class Usuario
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Contraseña { get; set; }

    public bool? SwAdministrador { get; set; }

    public virtual ICollection<HistorialFam> HistorialFams { get; set; } = new List<HistorialFam>();

    public virtual ICollection<HistorialMer> HistorialMers { get; set; } = new List<HistorialMer>();

    public virtual ICollection<HistorialMov> HistorialMovs { get; set; } = new List<HistorialMov>();

    public virtual ICollection<HistorialSubfam> HistorialSubfams { get; set; } = new List<HistorialSubfam>();
}
