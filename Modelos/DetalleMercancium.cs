using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class DetalleMercancium
{
    public int Id { get; set; }

    public int? IdDetalleMercancia { get; set; }

    public string? Nombre { get; set; }

    public string? NumeroDeSerie { get; set; }

    public bool? SwControlBorrado { get; set; }

    public virtual ICollection<DetMovimiento> DetMovimientos { get; set; } = new List<DetMovimiento>();

    public virtual Mercancium? IdDetalleMercanciaNavigation { get; set; }
}
