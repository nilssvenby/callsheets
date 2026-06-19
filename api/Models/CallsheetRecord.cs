using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace api.Models;

[Index(nameof(Guid), IsUnique = true)]
public class CallsheetRecord
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public Guid Guid { get; set; }

    [Required]
    [Column(TypeName = "jsonb")]
    public string CallsheetJson { get; set; } = "{}";
}
