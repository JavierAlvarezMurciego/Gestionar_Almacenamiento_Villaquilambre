using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class TxFamilium
{
    public int Id { get; set; }

    public string? NombreFamilia { get; set; }

    public bool? SwControlBorrado { get; set; }

    public virtual ICollection<HistorialFam> HistorialFams { get; set; } = new List<HistorialFam>();

    public virtual ICollection<TxSubfamilium> TxSubfamilia { get; set; } = new List<TxSubfamilium>();
}
