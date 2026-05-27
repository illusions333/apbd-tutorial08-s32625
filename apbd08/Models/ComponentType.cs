using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd08.Models;

[Table("ComponentTypes")]
public class ComponentType
{
    public int Id { get; set; }
    public string Abbreviation { get; set; }
    public string Name { get; set; }
    
    public ICollection<Component> Components { get; set; }
}