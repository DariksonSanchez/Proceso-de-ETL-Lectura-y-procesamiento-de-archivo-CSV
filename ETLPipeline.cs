using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace ConsoleApp2
{
    public class ETLPipeline
    {
        public void Ejecutar(string rutaArchivo, string tablaDestino, SqlConnection conexion)
        {
            var extractor = new Extractor();
            var transformer = new Transformer();
            var loader = new Loader();

            var datosCrudos = extractor.LeerCSV(rutaArchivo);
            var datosLimpios = transformer.Transformar(datosCrudos);
            loader.Cargar(datosLimpios, tablaDestino, conexion);
        }
    }
}
