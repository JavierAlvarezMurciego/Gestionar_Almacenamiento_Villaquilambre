
namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class MercanciaDTO
    {
        public int Id { get; set; }           
        public string Nombre { get; set; } = string.Empty;
        public string dMer { get; set; } = string.Empty;     
        public int Existencias { get; set; }  
        public int idUnid { get; set; }
        public string NombreUnidad { get; set; } = string.Empty; 
    }
}
