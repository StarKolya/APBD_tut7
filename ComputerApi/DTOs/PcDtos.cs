namespace ComputerApi.DTOs;

public record PcListItemDto(int Id, string Name, double Weight, int Warranty, DateTime CreatedAt, int Stock);

public record PcComponentsDto(
    int Id,
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PcComponentItemDto> Components
);

public record PcComponentItemDto(int Amount, ComponentDetailDto Component);

public record ComponentDetailDto(
    string Code,
    string Name,
    string Description,
    ManufacturerDto Manufacturer,
    ComponentTypeDto Type
);

public record ManufacturerDto(int Id, string Abbreviation, string FullName, DateOnly FoundationDate);

public record ComponentTypeDto(int Id, string Abbreviation, string Name);

public record PcCreateUpdateDto(
    string Name,
    double Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);
