using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class NombreTabla
    {
        public NombreTabla() { }

        private static readonly Dictionary<Type, string> NombrePersonalizado = new()
        {
            // Personalizo todos mis nombres de la tabla
             {typeof(HistorialMov),"Movimiento"},
             {typeof(HistorialFam),"Familia"},
             {typeof(HistorialSubfam),"Subfamilia"},
             {typeof(HistorialMer),"Producto"},
        };

        public static string ObtenerNombreNuevo<TEntity>(DbContext contexto) where TEntity : class
        {
            if(NombrePersonalizado.TryGetValue(typeof(TEntity), out var nomPersonalizado))
            {
                return nomPersonalizado;
            }

            var tipoEnt = contexto.Model.FindEntityType(typeof(TEntity));
            return tipoEnt.GetTableName() ?? typeof(TEntity).Name;
        }
    }
}
