namespace apbd08.DTOs;

public class ComponentDto
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public ManufacturerDto ComponentManufacturer { get; set; }
    public TypeDto ComponentType { get; set; }
}