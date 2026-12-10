using System;
using System.ComponentModel.DataAnnotations;

namespace intellectualconversationAPI.Models.Member
{
    public class GetProfileMember
    {
        [Key]
        public int userid { get; set; }
        public string? guid { get; set; }
        public int usertypeid { get; set; }
        public string? type { get; set; }
        public int accountstatusid { get; set; }
        public string? accountstatus { get; set; }
        public string? name { get; set; }
        public string? username { get; set; }
        public string? email { get; set; }
        public int zipcode { get; set; }
        public string? city { get; set; }
        public string? state { get; set; }
        public double? distanceinmiles { get; set; }
        public int count { get; set; }
        public int totalsparks { get; set; }
        public string? profile { get; set; }
        public DateTime? datelastpost { get; set; }
        public DateTime datelastlogin { get; set; }
        public DateTime dateadded { get; set; }
        public string? profileimagekey { get; set; }
        public string? profileimageurl { get; set; }
    }
 }
