
using System.ComponentModel.DataAnnotations;

namespace intellectualconversationAPI.Models
{
    public class SiteSetting
    {
        [Key]
        public int SiteSettingId { get; set; }
        public string SettingKey { get; set; } = string.Empty;
        public string SettingValue { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}
