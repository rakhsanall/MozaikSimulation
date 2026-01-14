using Microsoft.CodeAnalysis.Elfie.Diagnostics;

namespace MozaikMPA101.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public int PositionId { get; set; }
        public Position Position { get; set; }
    }
}
