using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class OrigenDestino
{
    public int Id { get; set; }

    public int? IdTipoOrigenDestino { get; set; }

    public string? NombreOrigenDestino { get; set; }

    public virtual ICollection<DetMovimiento> DetMovimientoIdDestinoNavigations { get; set; } = new List<DetMovimiento>();

    public virtual ICollection<DetMovimiento> DetMovimientoIdOrigenNavigations { get; set; } = new List<DetMovimiento>();
}
