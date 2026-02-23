using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class DetMovimiento
{
    public int Id { get; set; }

    public int? IdDetalleMovimiento { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? Cantidad { get; set; }

    public DateOnly? Fecha { get; set; }

    public bool? SwControlBorrado { get; set; }

    public virtual ICollection<HistorialMov> HistorialMovs { get; set; } = new List<HistorialMov>();

    public virtual OrigenDestino? IdDestinoNavigation { get; set; }

    public virtual DetalleMercancium? IdDetalleMovimientoNavigation { get; set; }

    public virtual OrigenDestino? IdOrigenNavigation { get; set; }
}
