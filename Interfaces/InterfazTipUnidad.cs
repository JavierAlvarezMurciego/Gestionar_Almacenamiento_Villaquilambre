using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazTipUnidad
    {
        Task<IEnumerable<TxTiposUnidade>> ObtenerTipoUnidad();
        Task<TxTiposUnidade> AnyadirTipoUnidad(string tipUnid);
        Task<TxTiposUnidade> EliminarTipoUnidad(int id);
    }

    public class RepositorioTipUnid : InterfazTipUnidad{
        private readonly AlmacenamientoContexto contexto;
        public RepositorioTipUnid(AlmacenamientoContexto contexto) { 
            this.contexto = contexto;
        }

        public async Task<IEnumerable<TxTiposUnidade>> ObtenerTipoUnidad()
        {
            return await contexto.TxTiposUnidades
                .Select(f => new TxTiposUnidade
                {
                    Id = f.Id,
                    NombreUnidad = f.NombreUnidad
                }).
                ToListAsync();
        }

        public async Task<TxTiposUnidade> AnyadirTipoUnidad(string tipUnid)
        {
            var unid = new TxTiposUnidade
            {
                NombreUnidad = tipUnid
            };
            await contexto.TxTiposUnidades.AddAsync(unid);
            await contexto.SaveChangesAsync();
            return unid;
        }
        public async Task<TxTiposUnidade> EliminarTipoUnidad(int id)
        {
            var unid = await contexto.TxTiposUnidades.FindAsync(id);

            contexto.TxTiposUnidades.Remove(unid);
            await contexto.SaveChangesAsync();
            return unid;
        }
    }
}
