using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication.Models;

namespace Models
{
    public enum MediaSortBy { Title, PublishDate, Likes }

    public class Media : Record
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string YoutubeId { get; set; }
        public DateTime PublishDate { get; set; } = DateTime.Now;

        public int OwnerId { get; set; } = 1;
        public bool Shared { get; set; } = true;
        [JsonIgnore]
        public User Owner => DB.Users.Get(OwnerId).Copy();
        public List<Like> GetLikesCount => this.Id != 0 ? DB.Likes.ToList().Where(l => l.MediaId == this.Id).ToList() : new List<Like>();
        public string GetLikedNames()
        {
            List<WebApplication.Models.Like> likes = this.GetLikesCount;
            string noms = "Usagers qui ont aimer ce media : ";
            for (int i = 0; i < likes.Count; i++)
            {

                noms += "\n" + DAL.DB.Users.Get(likes[i].UserId).Name;
            }
            return noms;
        }

        public override bool IsValid()
        {
            if (!HasRequiredLength(Title, 1)) return false;
            if (!HasRequiredLength(Category, 1)) return false;
            if (!HasRequiredLength(Description, 1)) return false;
            if (DB.Medias.ToList().Where(m => m.YoutubeId == YoutubeId && m.Id != Id).Any()) return false;
            return true;
        }
    }
}