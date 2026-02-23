using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazSubFamilia
    {
        Task<IEnumerable<SubFamiliaDTO>> ObtenerSubFamiliasPorFamilia(int idFamilia, string filtro);
    }

    public class RepositorioSubFamilia : InterfazSubFamilia
    {
        public readonly AlmacenamientoContexto contexto;

        public RepositorioSubFamilia(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<IEnumerable<SubFamiliaDTO>> ObtenerSubFamiliasPorFamilia(int idFamilia, string filtro)
        {
            var consulta = contexto.TxSubfamilia
                .Where(m => m.IdFamilia == idFamilia && !(m.SwControlBorrado ?? false))
                .Select(f => new SubFamiliaDTO
                {
                    Id = f.Id,
                    NombreSubFamilia = f.NombreSubfamilia ?? ""
                });

            if (!string.IsNullOrEmpty(filtro))
            {
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                consulta = consulta.Where(x => EF.Functions.Like(EF.Functions.Collate(x.NombreSubFamilia, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%"));
            }

            return await consulta.ToListAsync();
        }
    }
}
