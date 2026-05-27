using System.ComponentModel.DataAnnotations.Schema;

namespace apbd08.Models;

[Table("PCComponents")]
public class PCComponent
{
    [ForeignKey(nameof(PC))]
    public int PCId { get; set; }
    public PC PC { get; set; }
    
    [ForeignKey(nameof(Component))]
    public string ComponentCode { get; set; }
    public Component Component { get; set; }
    
    public int Amount { get; set; }
}