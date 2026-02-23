using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class Mercancium
{
    public int Id { get; set; }

    public int? IdTipoMercancia { get; set; }

    public int? IdUnidad { get; set; }

    public string? Nombre { get; set; }

    public bool? SwControlExistencias { get; set; }

    public int? Existencias { get; set; }

    public bool? SwControlBorrado { get; set; }

    public virtual ICollection<DetalleMercancium> DetalleMercancia { get; set; } = new List<DetalleMercancium>();

    public virtual ICollection<HistorialMer> HistorialMers { get; set; } = new List<HistorialMer>();

    public virtual TxSubfamilium? IdTipoMercanciaNavigation { get; set; }

    public virtual TxTiposUnidade? IdUnidadNavigation { get; set; }
}
