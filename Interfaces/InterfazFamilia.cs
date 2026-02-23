using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazFamilia
    {
        Task<IEnumerable<TxFamilium>> ObtenerFamilia(string filtro);
    };
        

    public class RepositorioFamilia : InterfazFamilia
    {
        private readonly AlmacenamientoContexto contexto;
        public RepositorioFamilia(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<IEnumerable<TxFamilium>> ObtenerFamilia(string filtro)
        {
            var consulta = contexto.TxFamilia
                      .Where(f => !(f.SwControlBorrado ?? false))  // Filtro los registros cuando el campo SwControlBorrado es false o null
                      .Select(f => new TxFamilium
                      {
                          Id = f.Id,
                          NombreFamilia = f.NombreFamilia
                      });

            if (!string.IsNullOrEmpty(filtro))
            {
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                consulta = consulta.Where(x => EF.Functions.Like(EF.Functions.Collate(x.NombreFamilia, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%"));
            }

            return await consulta.ToListAsync();
        }

    }
}
