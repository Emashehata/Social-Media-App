using Social_Media_App.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaAppData.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public DateTime DateCreated { get; set; }

        public int PostId { get; set; }
        public int UserId { get; set; }

        // Navigation properties
        public Post Post { get; set; }
        public User User { get; set; }
    }
}
