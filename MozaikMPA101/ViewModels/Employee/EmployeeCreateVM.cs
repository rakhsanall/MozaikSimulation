namespace MozaikMPA101.ViewModels.Employee
{
    public class EmployeeCreateVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IFormFile Image { get; set; }
        public int PositionId { get; set; }
    }
}
