namespace lab3.DTOs
{
    public class DepartmentDTO
    {
        public string DepartmentName { get; set; } = string.Empty;
        public List<string> EmployeeNames { get; set; } = new List<string>();
        public int StudentsCount { get; set; }
        public string Msg => StudentsCount > 1 ? "Overloaded" : "Normal";
    }
}
