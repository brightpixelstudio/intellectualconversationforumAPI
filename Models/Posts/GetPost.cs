using System;
using System.ComponentModel.DataAnnotations;

namespace intellectualconversationAPI.Models.Posts
{
    public class GetPost
    {
        [Key]
        public int postid { get; set; }
        public string? post { get; set; }
        public string? postguid { get; set; }
        public int userid { get; set; }
        public string? userguid { get; set; }
        public string? name { get; set; }
        public string? username { get; set; }
        public int postcatagoryid { get; set; }
        public string? catagory { get; set; }
        public int count { get; set; }
        public float rating { get; set; }
        public int ratingcount { get; set; }
        public int? userrating { get; set; }
        public DateTime dateadded { get; set; }
        public sbyte ispinned { get; set; }
        public string? type { get; set; }
        public string? city { get; set; }
        public string? state { get; set; }
        public int? zipcode { get; set; }
        public double? distanceinmiles { get; set; }
        public sbyte commentsclosed { get; set; }
        public string? profileimagekey { get; set; }
        public string? profileimageurl { get; set; }
        public List<PostImage> postimages { get; set; } = new();
    }
}
