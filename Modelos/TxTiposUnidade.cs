using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class TxTiposUnidade
{
    public int Id { get; set; }

    public string? NombreUnidad { get; set; }

    public virtual ICollection<Mercancium> Mercancia { get; set; } = new List<Mercancium>();
}
