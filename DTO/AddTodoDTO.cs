using System.ComponentModel.DataAnnotations;

namespace HelloAlpine.DTO;

public class AddTodoDTO
{

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";
}
