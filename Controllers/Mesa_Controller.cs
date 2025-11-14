
using Microsoft.Data.SqlClient;
using ReservasCRUD.Config;
using ReservasCRUD.Models;
using System.Data;

namespace ReservasCRUD.Controllers
{
    internal class Mesa_Controller
    {
        Conexion con = new Conexion();

        public void Insertar(Mesa_Model mesa)
        {
            string query = "INSERT INTO Mesas (NumeroMesa, Capacidad) VALUES (@num, @cap)";

            using (SqlConnection cn = con.getConexion())
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@num", mesa.NumeroMesa);
                cmd.Parameters.AddWithValue("@cap", mesa.Capacidad);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Obtener()
        {
            DataTable tabla = new DataTable();
            string query = "SELECT * FROM Mesas";

            using (SqlConnection cn = con.getConexion())
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cn.Open();
                tabla.Load(cmd.ExecuteReader());
            }
            return tabla;
        }

        public void Eliminar(int id)
        {
            string query = "DELETE FROM Mesas WHERE IdMesa=@id";

            using (SqlConnection cn = con.getConexion())
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
