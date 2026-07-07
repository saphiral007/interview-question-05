using InterviewQuestionAPI.DTOs;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Reflection;

namespace InterviewQuestionAPI.Infrastructure
{
    public class InterviewQuestionDbContext
    {
        public static string dbPath { get; } = Path.Combine(AppContext.BaseDirectory, "DbFilesData\\DBQueueManagementSystem.db");
        public static string dbConnectionString { get; } = $"Data Source={dbPath}";
        // โหลดไฟล์ SQL
        public static string? sqlCommand { get; set; }

        // เชื่อมต่อและสร้างไฟล์ฐานข้อมูล
        public static void ExecuteCommand(string sqlCommand)
        {
            // เชื่อมต่อและสร้างไฟล์ฐานข้อมูล
            using (var connection = new SqliteConnection(dbConnectionString))
            {
                connection.Open();
                // รันคำสั่ง SQL
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sqlCommand;
                    command.ExecuteNonQuery();
                }
            }
        }

        //// เชื่อมต่อและสร้างไฟล์ฐานข้อมูล
        public static List<QueueManagement> ExecuteReaderQueueManagement(int QueueID) 
        {
            //var list = new List<T>();
            List<QueueManagement> list = new List<QueueManagement>();
            using (var connection = new SqliteConnection(dbConnectionString))
            {
                connection.Open();
                string sqlCommand = QueueID == 0? $"SELECT * FROM QueueManagements" : 
                    $"SELECT QueueID, QueueNo, QueueText, QueueCurrent, created_at FROM QueueManagements where QueueID = {QueueID}";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sqlCommand;
                    //list = MapToList<T>(command.ExecuteReader());
                    using (var reader = command.ExecuteReader())
                    {
                       

                        while (reader.Read())
                        {
                            QueueManagement queueManagement = new QueueManagement();
                            queueManagement.QueueID = reader.GetName(0) == "QueueID" ? reader.GetInt32(0) : 0;
                            queueManagement.QueueNo = reader.GetName(1) == "QueueNo" ? reader.GetInt32(1) : 0;
                            queueManagement.QueueText = reader.GetName(2) == "QueueText" ? reader.GetString(2) : null;
                            queueManagement.QueueCurrent = reader.GetName(3) == "QueueCurrent" ? reader.GetString(3) : null;
                            queueManagement.created_at = reader.GetName(4) == "created_at" ? reader.GetDateTime(4) : DateTime.Now;
                            list.Add(queueManagement);
                        }
                    }
                }
                return list;
            }
        }
        /// <typeparam name="T"></typeparam>
        /// <param name="sourceList"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        //public static List<T> ExecuteReader<T>(string sqlCommand) where T : new()
        //{
        //    //var list = new List<T>();
        //    List<T> list = new List<T>();
        //    using (var connection = new SqliteConnection(dbConnectionString))
        //    {
        //        connection.Open();
        //        //string sql = "SELECT Id, Username, Password, CreatedAt FROM Users";

        //        using (var command = connection.CreateCommand())
        //        {
        //            command.CommandText = sqlCommand;
        //            //list = MapToList<T>(command.ExecuteReader());
        //            using (var reader = command.ExecuteReader())
        //            {
        //                PropertyInfo[] properties = typeof(T).GetProperties();

        //                while (reader.Read())
        //                {
        //                    var element = new T();
        //                    foreach (PropertyInfo prop in properties)
        //                    {
        //                        try
        //                        {
        //                            // Match column name with property name
        //                            int ordinal = reader.GetOrdinal(prop.Name);
        //                            if (!reader.IsDBNull(ordinal))
        //                            {
        //                                if (DateTime.TryParse(reader.GetValue(ordinal).ToString(), out DateTime validDate))
        //                                {
        //                                    // Use validDate here (it is now a proper System.DateTime object)
        //                                    prop.SetValue(element, validDate, null);
        //                                }
        //                                else
        //                                {
        //                                    prop.SetValue(element, reader.GetValue(ordinal), null);
        //                                }

        //                            }
        //                        }
        //                        catch (IndexOutOfRangeException)
        //                        {
        //                            // Skip properties that do not exist in the database reader selection
        //                            continue;
        //                        }
        //                    }
        //                    list.Add(element);
        //                }
        //            }
        //        }
        //        return list;
        //    }
        //}

        //public static List<T> MapToList<T>(this IDataReader reader) where T : new()
        //{
        //    var list = new List<T>();
        //    PropertyInfo[] properties = typeof(T).GetProperties();

        //    while (reader.Read())
        //    {
        //        var element = new T();
        //        foreach (PropertyInfo prop in properties)
        //        {
        //            try
        //            {
        //                // Match column name with property name
        //                int ordinal = reader.GetOrdinal(prop.Name);
        //                if (!reader.IsDBNull(ordinal))
        //                {
        //                    prop.SetValue(element, reader.GetValue(ordinal), null);
        //                }
        //            }
        //            catch (IndexOutOfRangeException)
        //            {
        //                // Skip properties that do not exist in the database reader selection
        //                continue;
        //            }
        //        }
        //        list.Add(element);
        //    }
        //    return list;
        //}
        //public List<T> Query<T>(string query) where T : new()
        //{
        //    List<T> res = new List<T>();
        //    MySqlCommand q = new MySqlCommand(query, this.db);
        //    MySqlDataReader r = q.ExecuteReader();
        //    while (r.Read())
        //    {
        //        T t = new T();

        //        for (int inc = 0; inc < r.FieldCount; inc++)
        //        {
        //            Type type = t.GetType();
        //            PropertyInfo prop = type.GetProperty(r.GetName(inc));
        //            prop.SetValue(t, r.GetValue(inc), null);
        //        }

        //        res.Add(t);
        //    }
        //    r.Close();

        //    return res;

        //}
        //public static List<T> DataReaderMapToList<T>(IDataReader dr)
        //{
        //    List<T> list = new List<T>();
        //    T obj = default(T);
        //    while (dr.Read())
        //    {
        //        obj = Activator.CreateInstance<T>();
        //        foreach (PropertyInfo prop in obj.GetType().GetProperties())
        //        {
        //            if (!object.Equals(dr[prop.Name], DBNull.Value))
        //            {
        //                prop.SetValue(obj, dr[prop.Name], null);
        //            }
        //        }
        //        list.Add(obj);
        //    }
        //    return list;
        //}

        //public static IEnumerable<T> Select<T>(this IDataReader reader, Func<IDataRecord, T> projection)
        //{
        //    if (reader == null) throw new ArgumentNullException(nameof(reader));
        //    if (projection == null) throw new ArgumentNullException(nameof(projection));

        //    while (reader.Read())
        //    {
        //        yield return projection(reader);
        //    }
        //}
        public static IEnumerable<T> Select<T>(List<T> sourceList, Func<T, bool> condition)
        {
            // คืนค่าเป็น List ใหม่เสมอ ทำให้สามารถนำ Method นี้ไปรับข้อมูลชุดใหม่มาคำนวณซ้ำได้ตลอด
            return sourceList.Where(condition);
        }
    }
}
