using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazHistSubFam
    {
        Task<IEnumerable<HistSubFamDTO>> ObtenerHistSubFam(string filtro);
    }

    public class RepositorioHistSubFam : InterfazHistSubFam
    {
        private readonly AlmacenamientoContexto contexto;

        public RepositorioHistSubFam(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task <IEnumerable<HistSubFamDTO>> ObtenerHistSubFam(string filtro)
        {
            var consulta =(from subCat in contexto.TxSubfamilia
                          join his in contexto.HistorialSubfams on subCat.Id equals his.IdSubfamilia
                          join usu in contexto.Usuarios on his.IdUsuario equals usu.Id
                          select new HistSubFamDTO
                          {
                              IdSubCat = subCat.Id,
                              IdHist = his.Id,
                              IdUsuario = usu.Id,
                              Nombre = usu.Nombre ?? "",
                              Apellido = usu.Apellido ?? "",
                              FechaHora = (DateTime)his.FechaHora,
                              Cambios = his.Cambios ?? ""
                          });

            //Filtrado para buscar en un campo NombreCompleto (Nombre y Apellido), por la fecha y por los cambios
            if (!string.IsNullOrEmpty(filtro))
            {
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                consulta = consulta.Where(x =>

                //Con este muestro dd/MM/yy
                EF.Functions.Like(EF.Functions.Collate(x.Nombre, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(EF.Functions.Collate(x.Apellido, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(EF.Functions.Collate(x.Cambios, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like((x.FechaHora.Day < 10 ? "0" + x.FechaHora.Day : x.FechaHora.Day.ToString()) + "/"
                + (x.FechaHora.Month < 10 ? "0" + x.FechaHora.Month : x.FechaHora.Month.ToString()) + "/"
                + (x.FechaHora.Year % 100).ToString(), $"%{filtro}%") //Filtra el año mediante los 2 últimos dígitos

                ||

                //Con este muestro dd/MM/yyyy
                EF.Functions.Like(EF.Functions.Collate(x.Nombre, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(EF.Functions.Collate(x.Apellido, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like(EF.Functions.Collate(x.Cambios, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                || EF.Functions.Like((x.FechaHora.Day < 10 ? "0" + x.FechaHora.Day : x.FechaHora.Day.ToString()) + "/"
                + (x.FechaHora.Month < 10 ? "0" + x.FechaHora.Month : x.FechaHora.Month.ToString()) + "/"
                + x.FechaHora.Year.ToString(), $"%{filtro}%")); //Filtra el año entero mediante 4 dígitos
            }

            return await consulta.ToListAsync();
        }
    }
}
