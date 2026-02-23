using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazOrigenDestino
    {
        Task<IEnumerable<OrigenDestino>> ObtenerNombreDestino();
        Task<IEnumerable<OrigenDestino>> ObtenerNombreOrigen();
        Task<OrigenDestino> AnyadirNombreOrigen(string nombreOrigen);
        Task<OrigenDestino> AnyadirNombreDestino(string nombreDestino);
    }

    public class RepositorioOrigenDestino : InterfazOrigenDestino
    {
        private readonly AlmacenamientoContexto contexto;
        public RepositorioOrigenDestino(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;   
        }

        public async Task<IEnumerable<OrigenDestino>> ObtenerNombreOrigen()
        {
            return await contexto.OrigenDestinos
                .Where(id => id.IdTipoOrigenDestino == 1) // El destino siempre será 1
                .Select(o => new OrigenDestino
                {
                    Id = o.Id,
                    NombreOrigenDestino = o.NombreOrigenDestino            
                }).ToListAsync();
        }
        public async Task<IEnumerable<OrigenDestino>> ObtenerNombreDestino()
        {
            return await contexto.OrigenDestinos
                .Where(id => id.IdTipoOrigenDestino == 2) // El destino siempre será 2
                .Select(o => new OrigenDestino
                {
                    Id = o.Id,
                    NombreOrigenDestino = o.NombreOrigenDestino                
                }).ToListAsync();
        }
        public async Task<OrigenDestino> AnyadirNombreOrigen(string nombreOrigen)
        {
            var origen = new OrigenDestino
            {
                IdTipoOrigenDestino = 1, // El destino siempre será 1
                NombreOrigenDestino = nombreOrigen
            };
            await contexto.OrigenDestinos.AddAsync(origen);
            await contexto.SaveChangesAsync();
            return origen;
        }
        public async Task<OrigenDestino> AnyadirNombreDestino(string nombreDestino)
        {
            var destino = new OrigenDestino
            {
                IdTipoOrigenDestino = 2, // El destino siempre será 2
                NombreOrigenDestino = nombreDestino
            };
            await contexto.OrigenDestinos.AddAsync(destino);  
            await contexto.SaveChangesAsync();
            return destino;
        }
    }
}
