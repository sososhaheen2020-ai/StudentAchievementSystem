using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace StudentAchievementSystem
{
    internal class DbConnection
    {
        private static string connectionString =
            "Server=127.0.0.1;Database=student_achievement_db;Uid=root;Pwd=;";

        // إنشاء اتصال بقاعدة البيانات
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // اختبار الاتصال بقاعدة البيانات
        public static string TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return "تم الاتصال بقاعدة البيانات بنجاح";
                }
            }
            catch (Exception ex)
            {
                return "فشل الاتصال: " + ex.Message;
            }
        }
    }
}