using ZooAPI.Models.DTOs;
using ZooAPI.Models.Entities;
using ZooAPI.Repositories;

namespace ZooAPI.Services;

public class FarmParcelService : IFarmParcelService
{
    private readonly IFarmParcelRepository _farmParcelRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IParcelRepository _parcelRepository;

    public FarmParcelService(
        IFarmParcelRepository farmParcelRepository,
        IFarmRepository farmRepository,
        IParcelRepository parcelRepository)
    {
        _farmParcelRepository = farmParcelRepository;
        _farmRepository = farmRepository;
        _parcelRepository = parcelRepository;
    }

    public async Task<(FarmParcelResponseDto? Result, string? Error, int StatusCode)> AssignParcelAsync(
        CreateFarmParcelDto dto,
        CancellationToken cancellationToken = default)
    {
        if (!await _farmRepository.ExistsAsync(dto.FarmId, cancellationToken))
            return (null, $"Gospodarstwo o id {dto.FarmId} nie istnieje.", StatusCodes.Status404NotFound);

        if (await _parcelRepository.GetByIdAsync(dto.ParcelId, cancellationToken) is null)
            return (null, $"Działka o id {dto.ParcelId} nie istnieje.", StatusCodes.Status404NotFound);

        if (await _farmParcelRepository.ExistsAssignmentAsync(dto.FarmId, dto.ParcelId, cancellationToken))
            return (null, "Ta działka jest już przypisana do tego gospodarstwa.", StatusCodes.Status409Conflict);

        var entity = new FarmParcel
        {
            FarmId = dto.FarmId,
            ParcelId = dto.ParcelId,
            CropType = dto.CropType.Trim()
        };

        var created = await _farmParcelRepository.AddAsync(entity, cancellationToken);
        await _farmParcelRepository.SaveChangesAsync(cancellationToken);

        return (new FarmParcelResponseDto
        {
            Id = created.Id,
            FarmId = created.FarmId,
            ParcelId = created.ParcelId,
            CropType = created.CropType
        }, null, StatusCodes.Status201Created);
    }
}
