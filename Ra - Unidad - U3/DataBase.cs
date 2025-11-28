using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; //llamando a la funcion MySql

namespace Ra___Unidad___U3
{
    internal class DataBase
    {
        //Creacion de funcion "datos de acceso"
        private string connectionString = "server=localhost;database=aoropuerto;uid=root;pwd=;";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
