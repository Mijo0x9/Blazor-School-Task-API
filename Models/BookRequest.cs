using System.ComponentModel.DataAnnotations;

namespace MyApp.Models;

public class BookRequest
{
    [Required(ErrorMessage = "Vul je naam in.")]
    [StringLength(50, ErrorMessage = "Naam mag maximaal 50 tekens zijn.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Vul je klas in.")]
    [StringLength(20, ErrorMessage = "Klas mag maximaal 20 tekens zijn.")]
    public string? Class { get; set; }

    [Required(ErrorMessage = "Vul je e-mailadres in.")]
    [EmailAddress(ErrorMessage = "Vul een geldig e-mailadres in.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vul de titel van het boek in.")]
    [StringLength(100, ErrorMessage = "Titel mag maximaal 100 tekens zijn.")]
    public string? BookTitle { get; set; }

    [StringLength(100, ErrorMessage = "Auteur mag maximaal 100 tekens zijn.")]
    public string? Author { get; set; }

    [Required(ErrorMessage = "Vul de reden van je aanvraag in.")]
    [StringLength(500, ErrorMessage = "Reden mag maximaal 500 tekens zijn.")]
    public string? Reason { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DesiredDate { get; set; }
}