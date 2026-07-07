namespace InterviewQuestionAPI.Services
{
    public class QueueManagementService
    {
        public void Insert_Queue(int QueueNo, string QueueText, string CurrentQueue)
        {
            string sqlcommand = $"INSERT INTO QueueManagement (QueueNo, QueueText, CurrentQueue) VALUES ({QueueNo}, '{QueueText}', '{CurrentQueue}')";
        }
    }
}
