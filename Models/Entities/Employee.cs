namespace CRUD.Models.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public String? Phone { get; set; }
        public decimal Salery { get; set; }
    }
}
