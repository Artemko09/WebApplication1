using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public record CreateNewGameDto(
            [Required][StringLength(50)] string Name,
            [Range(1, 50)] int GenreId,
            [Range(1, 100)] decimal Price,
            DateOnly ReleaseDate
    );
}
