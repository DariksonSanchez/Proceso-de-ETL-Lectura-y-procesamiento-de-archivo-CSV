using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp2
{
    public class Extractor
    {
        public List<string[]> LeerCSV(string ruta)
        {
            return File.ReadAllLines(ruta)
                       .Where(linea => !string.IsNullOrWhiteSpace(linea))
                       .Skip(1) 
                       .Select(linea => linea.Split(','))
                       .Where(columnas => columnas.Length == 4 && columnas[0] != "ClienteID") 
                       .ToList();
        }

    }
}
