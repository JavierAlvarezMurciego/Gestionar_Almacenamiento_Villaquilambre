# Gestionar_Alamacen

Proyecto de ejemplo para gestionar inventario de obra con C# y Entity Framework Core.

## Comando Scaffold

Para generar clases desde la base de datos sin sobrescribir las existentes poner en la terminal:

```bash
dotnet ef dbcontext scaffold "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=inventario_obra;Integrated Security=True;" Microsoft.EntityFrameworkCore.SqlServer -o Modelos -c AlmacenamientoContexto

Si se quiere sobreescribir el archivo se pone --force al final, pero hay que tener cuidado!!!