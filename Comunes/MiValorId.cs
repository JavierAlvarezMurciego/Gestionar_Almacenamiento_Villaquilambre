
namespace Gestionar_Almacen_Mejorado.Comunes
{
    /*
     * Clase que contiene propiedades estáticas para guardar valores compartidos
     */
    public class MiValorId
    {
        public static int ValorCompartidoCat { get; set; }
        public static string ValorCompartidoNomCat { get; set; } = string.Empty;
        public static int ValorCompartidoSubCat { get; set; }
        public static string ValorCompartidoNomSubCat { get; set; } = string.Empty;
        public static int ValorCompartidoProd { get; set; }
        public static string ValorCompartidoNomProd { get; set; } = string.Empty;
        public static int ValorCompartidoUnid { get; set; }
        public static string ValorCompartidoNomUnid { get; set; } = string.Empty;
        public static int ValorCompartidoDetMov { get; set; }
        public static int ValorCompartidoDetMer{ get; set; }
        public static int ValorCompartidoDetMerId{ get; set; }
        public static int ValorCompartidoOrig{ get; set; }
        public static string ValorCompartidoNomOrig { get; set; } = string.Empty;
        public static int ValorCompartidoDest{ get; set; }
        public static string ValorCompartidoNomDest { get; set; } = string.Empty;
        public static string ValorCompartidoLosCambios{ get; set; } = string.Empty;
        public static int ValorCompartidoExistencias{ get; set; }
        public static int ValorCompartidoIdUsuario {  get; set; }
        public static string ValorCompartidoFechaAntMov {  get; set; } = string.Empty;        
        public static string ValorCompartidoNombreCompleto {  get; set; } = string.Empty;
        public static bool ValorCompartidoAdmin { get; set; }

    }
}
