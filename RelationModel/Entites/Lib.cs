
namespace RelationModel.Entites;

public class Lib
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public ICollection<TCard> TCards { get; set; }
    public ICollection<SCard> SCards { get; set; }
}