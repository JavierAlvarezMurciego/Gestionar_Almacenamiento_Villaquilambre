
namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class SubFamiliaDTO
    {
        public int Id { get; set; }
        public int IdFamilia { get; set; }
        public string NombreSubFamilia { get; set; } = string.Empty;
        public bool Sw_ControlBorrado { get; set; }
    }
}
