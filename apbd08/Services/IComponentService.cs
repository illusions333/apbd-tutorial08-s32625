using apbd08.DTOs;

namespace apbd08.Services;

public interface IComponentService
{
    Task<List<GetPcDto>> GetPCs();
    Task<PcWithComponentsDto> GetPcWithComponents(int id);
    Task<GetPcDto> AddPc(PostOrPutPcDto pc);
    Task UpdatePc(int id, PostOrPutPcDto pc);
    Task DeletePc(int id);
}