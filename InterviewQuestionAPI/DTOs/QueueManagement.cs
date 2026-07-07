namespace InterviewQuestionAPI.DTOs
{
    public class QueueManagement
    {
        public long QueueID { get; set; }
        public long QueueNo { get; set; }
        public string? QueueText { get; set; }
        public string? QueueCurrent { get; set; }
        public DateTime created_at { get; set; }
    }
}
