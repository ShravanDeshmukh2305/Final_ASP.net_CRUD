namespace CRUD.Models
{
    public class UpdateEmployeeDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public String? Phone { get; set; }
        public decimal Salery { get; set; }
    }
}
