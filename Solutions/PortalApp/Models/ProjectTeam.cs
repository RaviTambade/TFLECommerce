namespace PortalApp.Models;
public class ProjectTeam
{
    private List<Student> students=new List<Student>();
    public ProjectTeam()
    {
        Student s=new Student();
        s.Id=45;
        s.FirstName="Anish";
        s.LastName="Adak";

        students.Add(s);
        students.Add(new Student{ Id=32, FirstName="Pranav", LastName="Waghmode"});

    }

    public List<Student> GetAllStudents()
    {
        return students;
    }
}