using System.ComponentModel.DataAnnotations.Schema;

namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class HistSubFamDTO
    {
        public int IdSubCat { get; set; }
        public int IdProd { get; set; }
        public int IdHist { get; set; }
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        [Column("Fecha/Hora")]
        public DateTime FechaHora { get; set; }
        public string Cambios { get; set; } = string.Empty;
    }
}
