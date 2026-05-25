using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5_19881837
{
    internal class conexion
    {
            public string servidor, usuario, clave, db;
            public string cadena;
            public void conec()
            {
                servidor = "LAPTOP-GGOC9T3P\\SQLEXPRESS";
                db = "DB_Avanzada";
                usuario = "sa";
                clave = "123";
                cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db + ";TrustServerCertificate=True;";
            }
    }
}
