namespace IMS.Desktop.Models
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SaveCategoryDto
    {
        public string Name { get; set; } = string.Empty;
    }
}
