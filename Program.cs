using System;
using Microsoft.Data.SqlClient;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            string conexion = @"Server=DAR1KSON\MSSQLSERVER2;Database=OpinionesClientesDB;Trusted_Connection=True;Encrypt=False;";

            try
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    Console.WriteLine(" Conexión exitosa.");

                    var pipeline = new ETLPipeline();
                    pipeline.Ejecutar("Clientes.csv", "Cliente", conn);

                    Console.WriteLine(" Proceso ETL completado.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error: " + ex.Message);
            }
        }
    }
}
