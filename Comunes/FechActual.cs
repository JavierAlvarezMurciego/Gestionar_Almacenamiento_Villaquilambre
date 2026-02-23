
namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class FechActual
    {
        private DateOnly fechaActual;
        private string dia,mes,anyio,concat;
        public FechActual() {
            fechaActual = DateOnly.FromDateTime(DateTime.Now);
            dia = fechaActual.Day.ToString();
            mes = fechaActual.Month.ToString();
            anyio = fechaActual.Year.ToString();
            concat = dia + "-" + mes + "-" + anyio;
        }
        public String getFechActual()
        {
            return concat.ToString();                       
        }

    }
}
