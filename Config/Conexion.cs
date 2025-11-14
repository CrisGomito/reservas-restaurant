
using Microsoft.Data.SqlClient;

namespace ReservasCRUD.Config
{
    internal class Conexion
    {
        private readonly string cadena_conexion =
    "server=.\\SQLEXPRESS;" +
    "Database=reservasrest;" +
    "User Id=cris;" +
    "Password=12345;" +
    "Encrypt=True;" +
    "TrustServerCertificate=True;";
        public SqlConnection getConexion()
        {
            return new SqlConnection(cadena_conexion);
        }
    }
}
