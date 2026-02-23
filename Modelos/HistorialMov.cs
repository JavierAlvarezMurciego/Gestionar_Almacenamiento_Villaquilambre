using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class HistorialMov
{
    public int Id { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdMovimiento { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Cambios { get; set; }

    public virtual DetMovimiento? IdMovimientoNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
