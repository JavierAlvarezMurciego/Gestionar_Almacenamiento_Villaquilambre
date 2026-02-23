
namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class DetalleMovimientoDTO
    {
        public int Id { get; set; }
        public int IdDetalleMovimiento { get; set; }
        public int IdDetalleMercancia { get; set; }
        public int IdOrigen { get; set; }
        public int IdDestino { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string NombreOrg{ get; set; } = string.Empty;
        public string NombreDest{ get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public DateOnly Fecha { get; set; }
        public bool Sw_ControlBorrado { get; set; }
    }
}
