namespace CRUD.Models
{
    public class AddEmployeeDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public String? Phone { get; set; }
        public decimal Salery { get; set; }
    }
}
