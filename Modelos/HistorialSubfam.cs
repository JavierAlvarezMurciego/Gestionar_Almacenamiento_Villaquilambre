using System;
using System.Collections.Generic;

namespace Gestionar_Almacen_Mejorado.ModelosPrueba;

public partial class HistorialSubfam
{
    public int Id { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdSubfamilia { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Cambios { get; set; }

    public virtual TxSubfamilium? IdSubfamiliaNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
