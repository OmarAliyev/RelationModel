
namespace RelationModel.Entites;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public int GroupId { get; set; }
    public string Term { get; set; }

    public Group Group { get; set; }
    public ICollection<SCard> SCards { get; set; }
}
