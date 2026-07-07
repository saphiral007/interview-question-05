using Microsoft.Data.Sqlite;

namespace InterviewQuestionAPI.Infrastructure
{
    public class HttpContextHelper
    {
        static SqliteConnection connection = new SqliteConnection("Data Source=DbFilesData\\DBQueueManagementSystem.db");
    }
}
