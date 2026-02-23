using Gestionar_Almacen_Mejorado.Comunes;
using Gestionar_Almacen_Mejorado.ModelosPrueba;
using Microsoft.EntityFrameworkCore;

namespace Gestionar_Almacen_Mejorado.Interfaces
{
    public interface InterfazDetMovimiento
    {
        Task<IEnumerable<DetalleMovimientoDTO>> ObtenerMovimiento(string filtro = null, DateTime? desde = null, DateTime? hasta = null);
    }

    public class RepositorioDetMovimiento : InterfazDetMovimiento
    {
        public readonly AlmacenamientoContexto contexto;

        public RepositorioDetMovimiento(AlmacenamientoContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<IEnumerable<DetalleMovimientoDTO>> ObtenerMovimiento(string filtro = null, DateTime? desde = null, DateTime? hasta = null){

            var consulta = (from cat in contexto.Mercancia
                            join detmer in contexto.DetalleMercancia on cat.Id equals detmer.IdDetalleMercancia
                            join detmov in contexto.DetMovimientos on detmer.Id equals detmov.IdDetalleMovimiento
                            join org in contexto.OrigenDestinos on detmov.IdOrigen equals org.Id
                            join dest in contexto.OrigenDestinos on detmov.IdDestino equals dest.Id
                            where detmov.SwControlBorrado == false
                            select new DetalleMovimientoDTO
                            {
                                Id = detmov.Id,
                                IdDetalleMercancia = detmer.IdDetalleMercancia ?? 0,
                                IdOrigen = org.Id,
                                IdDestino = dest.Id,
                                NombreProducto = cat.Nombre ?? "", 
                                Cantidad = detmov.Cantidad ?? 0, // Si es null, usa el 0
                                Fecha = detmov.Fecha.HasValue ? (DateOnly)detmov.Fecha.Value: DateOnly.MinValue, // Convierte a DateOnly; si Fecha es null, usa DateOnly.MinValue como valor por defecto
                                NombreOrg = org.NombreOrigenDestino ?? "",
                                NombreDest = dest.NombreOrigenDestino ?? ""
                            });

                
            //Esto es para buscar mediante el filtrado
            if(!string.IsNullOrEmpty(filtro))
            {
                bool esFecha = DateOnly.TryParse(filtro, out DateOnly fechaBuscada);
                // Collate y el string puesto para que al usuario si no pone cualquier tipo de acento me lo busque por igual
                consulta = consulta.Where(x =>

                //Con este muestro dd/MM/yy
                EF.Functions.Like(EF.Functions.Collate(x.NombreProducto, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like(EF.Functions.Collate(x.NombreOrg, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like(EF.Functions.Collate(x.NombreDest, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like((x.Fecha.Day < 10 ? "0" + x.Fecha.Day : x.Fecha.Day.ToString()) + "/"
                     + (x.Fecha.Month < 10 ? "0" + x.Fecha.Month : x.Fecha.Month.ToString()) + "/"
                     + ((x.Fecha.Year % 100).ToString()) , $"%{filtro}%") //Filtra el año mediante los 2 últimos dígitos

                ||

                //Con este muestro dd/MM/yyyy
                EF.Functions.Like(EF.Functions.Collate(x.NombreProducto, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like(EF.Functions.Collate(x.NombreOrg, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like(EF.Functions.Collate(x.NombreDest, "SQL_Latin1_General_CP1_CI_AI"), $"%{filtro}%")
                    || EF.Functions.Like((x.Fecha.Day < 10 ? "0" + x.Fecha.Day : x.Fecha.Day.ToString()) + "/"
                     + (x.Fecha.Month < 10 ? "0" + x.Fecha.Month : x.Fecha.Month.ToString()) + "/"
                     + (x.Fecha.Year.ToString()), $"%{filtro}%")); //Filtra el año entero mediante 4 dígitos
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(x => x.Fecha >= DateOnly.FromDateTime(desde.Value));
            }
            if (hasta.HasValue)
            {
                consulta = consulta.Where(x => x.Fecha <= DateOnly.FromDateTime(hasta.Value));
            }

            return await consulta.ToListAsync();
        }
    }
}
