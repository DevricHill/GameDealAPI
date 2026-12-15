using System.ComponentModel.DataAnnotations;

namespace GameDealAPI.DTO
{
    public record GameSearchQueryDto
        (
            [Required(ErrorMessage = "A search query is required.")]
            [StringLength(100, MinimumLength = 1, ErrorMessage = "Query must be between 1 and 100 characters.")] string Query
        );
}
