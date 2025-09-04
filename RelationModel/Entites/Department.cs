namespace RelationModel.Entites;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }

    public ICollection<Teacher> Teachers { get; set; }
}