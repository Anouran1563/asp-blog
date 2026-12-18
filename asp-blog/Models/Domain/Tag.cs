namespace AspBlog.Models.Domain
{
    public class Tag
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? DisplayName { get; set; }
        public ICollection<BlogpostTag> BlogpostTags { get; set; } = new List<BlogpostTag>();
    }
}
