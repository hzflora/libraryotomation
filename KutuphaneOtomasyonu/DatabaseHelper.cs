using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace KutuphaneOtomasyonu
{
    public class DatabaseHelper
    {
        // Veritabanı bağlantı cümlen (Eğer MySQL şifren farklıysa "Pwd=" kısmını değiştirmeyi unutma)
        private string connectionString = "Server=localhost;Database=KutuphaneDB;Uid=root;Pwd=atakan123!;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}