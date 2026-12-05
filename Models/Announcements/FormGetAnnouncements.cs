namespace intellectualconversationforumAPI.Models.Announcement
{
    public class FormGetAnnouncements
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool ActiveOnly { get; set; }
    }
}
