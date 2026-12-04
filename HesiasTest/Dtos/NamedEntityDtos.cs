using System.ComponentModel.DataAnnotations;

namespace HesiasTest.Dtos;

public record NamedEntityDto(long Id, string Name, string? Slug, int GameCount);

public record NamedEntityRequest([Required, MaxLength(255)] string Name);
