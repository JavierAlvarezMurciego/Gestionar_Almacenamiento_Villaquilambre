using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazDetMer
    {
        Task<IEnumerable<DetalleMercancium>> ObtenerDetMercancia(int idProd);
    }

    public class RepositorioDetMer : InterfazDetMer
    {
        private readonly AlmacenamientoContexto contexto;
        public RepositorioDetMer(AlmacenamientoContexto contexto) {
            this.contexto = contexto;
        }

        public async Task<IEnumerable<DetalleMercancium>> ObtenerDetMercancia(int idProd)
        {
            return await contexto.DetalleMercancia
                .Where(v => v.IdDetalleMercancia == idProd)
                .Select(d => new DetalleMercancium
                {
                    Id = d.Id
                }).ToListAsync();
        }
    }
}


