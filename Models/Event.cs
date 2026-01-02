using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Event
{
    public int Id {get; set;}
    [Required(ErrorMessage = "Event name is required")]
    [MaxLength(100, ErrorMessage = "Event name cannot exceed 100 characters")]
    public string Name {get; set;}
    [Required(ErrorMessage = "Event date is required")]
    public DateTime Date {get; set;}
    [Required(ErrorMessage = "Event location is required")]
    [MaxLength(100,ErrorMessage ="Event Location cannot exceed 100 characters")]
    public string Location {get; set;}
}
