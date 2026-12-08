using System;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.Models
{
    public class BlogResponse
    {
        protected BlogResponse() { }

        // Sikker constructor der håndhæver objektinvarians ved oprettelse
        public BlogResponse(int blogEntryId, string author, BlogContent content, DateTime responseDate)
        {
            if (blogEntryId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(blogEntryId), "BlogEntryId skal være et positivt tal.");
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Forfatter må ikke være tom.", nameof(author));
            }

            if (content is null)
            {
                throw new ArgumentNullException(nameof(content), "Kommentarindhold må ikke være null.");
            }

            BlogEntryId = blogEntryId;
            Author = author.Trim();
            Contents = content.Value;
            ResponseDate = responseDate;
        }

        public int Id { get; private set; }
        public int BlogEntryId { get; private set; }
        public DateTime ResponseDate { get; private set; }
        public string Author { get; private set; }
        public string Contents { get; private set; }

        public virtual BlogEntry BlogEntry { get; private set; }
    }
}
