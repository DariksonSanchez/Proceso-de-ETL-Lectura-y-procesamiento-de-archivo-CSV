using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ConsoleApp2
{
    public class Loader
    {
        public void Cargar(List<string[]> datos, string tabla, SqlConnection conexion)
        {
            foreach (var fila in datos)
            {
                
                if (fila.Length < 4)
                {
                    Console.WriteLine(" Fila incompleta, se omitirá: " + string.Join(",", fila));
                    continue;
                }

                
                if (!int.TryParse(fila[0], out int clienteID) || !int.TryParse(fila[3], out int edad))
                {
                    Console.WriteLine(" Datos inválidos, se omitirá: " + string.Join(",", fila));
                    continue;
                }

                string nombre = fila[1].Trim();
                string correo = fila[2].Trim().ToLower();

                try
                {
                    var comando = new SqlCommand(
                        $"INSERT INTO {tabla} (ClienteID, Nombre, Correo, Edad) VALUES (@id, @nombre, @correo, @edad)",
                        conexion);

                    comando.Parameters.AddWithValue("@id", clienteID);
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@correo", correo);
                    comando.Parameters.AddWithValue("@edad", edad);

                    comando.ExecuteNonQuery();
                    Console.WriteLine($" Insertado: {clienteID}, {nombre}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error al insertar fila: {string.Join(",", fila)}");
                    Console.WriteLine("   Detalle: " + ex.Message);
                }
            }
        }
    }
}