using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2
{
    public class Transformer
    {
        public List<string[]> Transformar(List<string[]> datos)
        {
            var transformados = new List<string[]>();

            foreach (var row in datos)
            {

                if (row.Length < 4)
                {
                    Console.WriteLine(" Fila incompleta, se omitirá: " + string.Join(",", row));
                    continue;
                }


                if (!int.TryParse(row[0], out int clienteID) || !int.TryParse(row[3], out int edad))
                {
                    Console.WriteLine(" Datos inválidos, se omitirá: " + string.Join(",", row));
                    continue;
                }


                string nombre = row[1].Trim();
                string correo = row[2].Trim().ToLower();

                transformados.Add(new string[]
                {
                    clienteID.ToString(),
                    nombre,
                    correo,
                    edad.ToString()
                });
            }

            return transformados.Distinct().ToList();
        }
    }
}