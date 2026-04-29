namespace ExcuseMeSingleton.Models
{
    public class Excuse
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public CategoryEnum Category { get; set; } = CategoryEnum.Технічна;
    }
}
