
using Microsoft.Data.SqlClient;
using ReservasCRUD.Config;
using ReservasCRUD.Models;
using System.Data;

namespace ReservasCRUD.Controllers
{
    internal class Reserva_Controller
    {
        Conexion con = new Conexion();

        public void Insertar(Reserva_Model r)
        {
            string query = @"INSERT INTO Reservaciones (IdMesa, IdCliente, FechaReserva)
                             VALUES (@m, @c, @f)";
            using (SqlConnection cn = con.getConexion())
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@m", r.IdMesa);
                cmd.Parameters.AddWithValue("@c", r.IdCliente);
                cmd.Parameters.AddWithValue("@f", r.FechaReserva);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Obtener()
        {
            DataTable tabla = new DataTable();
            string query = @"SELECT r.IdReserva, c.Nombre AS Cliente, m.NumeroMesa AS Mesa, r.FechaReserva
                             FROM Reservaciones r
                             INNER JOIN Clientes c ON r.IdCliente = c.IdCliente
                             INNER JOIN Mesas m ON r.IdMesa = m.IdMesa";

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
            string query = "DELETE FROM Reservaciones WHERE IdReserva=@id";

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
