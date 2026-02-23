using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class TxSubfamilium
{
    public int Id { get; set; }

    public int? IdFamilia { get; set; }

    public string? NombreSubfamilia { get; set; }

    public bool? SwControlBorrado { get; set; }

    public virtual ICollection<HistorialSubfam> HistorialSubfams { get; set; } = new List<HistorialSubfam>();

    public virtual TxFamilium? IdFamiliaNavigation { get; set; }

    public virtual ICollection<Mercancium> Mercancia { get; set; } = new List<Mercancium>();
}
