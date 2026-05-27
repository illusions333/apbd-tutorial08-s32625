using System.ComponentModel.DataAnnotations;

namespace apbd08.DTOs;

public class PostOrPutPcDto
{
    [MaxLength(50)]
    public string Name { get; set; }
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}