namespace Train.Models
{
    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
    }
}
