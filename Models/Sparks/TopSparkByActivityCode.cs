using System.ComponentModel.DataAnnotations;

namespace intellectualconversationforumAPI.Models.Sparks
{
    public class GetSparkstopByActivityCode
    {
        [Key]
        public int SparksActivityId { get; set; }
        public string ActivityCode { get; set; } = string.Empty;
        public string ActivityName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Guid { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Profile { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public double? DistanceInMiles{ get; set; }
        public int TotalSparks { get; set; }
        public int ActivityCount { get; set; }
        public int RankNumber { get; set; }
        public string? ProfileImageKey { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
