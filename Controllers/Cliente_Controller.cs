
using Microsoft.Data.SqlClient;
using ReservasCRUD.Config;
using ReservasCRUD.Models;
using System.Data;

namespace ReservasCRUD.Controllers
{
    internal class Cliente_Controller
    {
        Conexion con = new Conexion();

        public void Insertar(Cliente_Model c)
        {
            string query = "INSERT INTO Clientes (Nombre, Telefono) VALUES (@n, @t)";
            using (SqlConnection cn = con.getConexion())
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@n", c.Nombre);
                cmd.Parameters.AddWithValue("@t", c.Telefono);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Obtener()
        {
            DataTable tabla = new DataTable();
            string query = "SELECT * FROM Clientes";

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
            string query = "DELETE FROM Clientes WHERE IdCliente=@id";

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
