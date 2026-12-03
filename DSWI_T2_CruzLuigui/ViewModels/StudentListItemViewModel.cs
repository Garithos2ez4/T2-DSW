namespace DSWI_T2_CruzLuigui.ViewModels;

public class StudentListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public List<string> Courses { get; set; } = new();
}
