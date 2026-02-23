using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{ 
    public interface InterfazMercancia
    {
        Task<IEnumerable<MercanciaDTO>> ObtenerMercanciasPorSubcategoria(int idSubcategoria, string filtro);
        Task<IEnumerable<MercanciaDTO>> ObtenerMercanciaId();

    }

    public class RepositorioMercancia : InterfazMercancia
    {
        private readonly AlmacenamientoContexto contexto;

        public RepositorioMercancia(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<IEnumerable<MercanciaDTO>> ObtenerMercanciasPorSubcategoria(int idSubcategoria,string filtro)
        {
            var consulta = (from subfam in contexto.TxSubfamilia
                          join cat in contexto.Mercancia
                          on subfam.Id equals cat.IdTipoMercancia
                          join unid in contexto.TxTiposUnidades
                          on cat.IdUnidad equals unid.Id
                          join detmer in contexto.DetalleMercancia
                          on cat.Id equals detmer.IdDetalleMercancia
                          where subfam.Id == idSubcategoria &&
                          cat.SwControlBorrado == false
                          select new MercanciaDTO
                          {
                              Id = cat.Id,
                              Nombre = cat.Nombre ?? "",
                              dMer = detmer.Nombre ?? "",
                              Existencias = cat.Existencias ?? 0,
                              idUnid = unid.Id,
                              NombreUnidad = unid.NombreUnidad ?? ""
                          });

            //Filtrado para buscar el Nombre del producto o el nombre de la unidad del producto
            if (!string.IsNullOrEmpty(filtro))
            {
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                consulta = consulta.Where(x => EF.Functions.Like(EF.Functions.Collate(x.Nombre, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(x.NombreUnidad, $"%{filtro}%"));
            }

            return await consulta.ToListAsync();
        }

        public async Task<IEnumerable<MercanciaDTO>> ObtenerMercanciaId()
        {
            return await (from subfam in contexto.TxSubfamilia
                          join cat in contexto.Mercancia
                          on subfam.Id equals cat.IdTipoMercancia
                          join unid in contexto.TxTiposUnidades
                          on cat.IdUnidad equals unid.Id
                          join detmer in contexto.DetalleMercancia
                          on cat.Id equals detmer.IdDetalleMercancia
                          where cat.SwControlBorrado == false
                          select new MercanciaDTO
                          {
                              Id = cat.Id,
                              Nombre = cat.Nombre ?? "",
                              dMer = detmer.Nombre ?? "",
                              Existencias = cat.Existencias ?? 0,
                              idUnid = unid.Id,
                              NombreUnidad = unid.NombreUnidad ?? ""
                          }).ToListAsync();
        }
    }
}
