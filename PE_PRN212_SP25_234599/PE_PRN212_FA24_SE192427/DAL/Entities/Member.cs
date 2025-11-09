using System;
using System.Collections.Generic;

#nullable disable

namespace DAL.Entities
{
    public partial class Member
    {
        public string MemberId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Status { get; set; }
        public int RoleId { get; set; }
    }
}
