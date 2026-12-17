namespace Oil_System.Models
{
    public class CategoryAttribute : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        public string UniteType { get; set; } = string.Empty;
        public string UniteLabel { get; set; } = string.Empty;


    }
}
