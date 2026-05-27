using System.ComponentModel.DataAnnotations.Schema;

namespace apbd08.Models;

[Table("Components")]
public class Component
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    [ForeignKey(nameof(ComponentManufacturer))]
    public int ComponentManufacturerId { get; set; }
    public ComponentManufacturer ComponentManufacturer { get; set; }
    
    [ForeignKey(nameof(ComponentType))]
    public int ComponentTypeId { get; set; }
    public ComponentType ComponentType { get; set; }
    
    public ICollection<PCComponent> PCComponents { get; set; }
}