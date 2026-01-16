using System;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ConexionBD
    {
        private string connectionString = "Server=.; Database= MiTienda; Integrated Security= true;";
        public SqlConnection ObtenerConexion() 
        { try 
            { SqlConnection conexion = new SqlConnection(connectionString); 
                
                conexion.Open(); return conexion; 
            } 
            catch (Exception ex) 
            { 
                throw new Exception("Error al conectar: " + ex.Message); 
            
            } 
        }

        public bool ProbarConexion() 
        { try 
            
            { using (SqlConnection con = ObtenerConexion()) 
                
                { return con.State == System.Data.ConnectionState.Open; } 
            } catch 
            
            { return false; } 
        }
    }
}
 