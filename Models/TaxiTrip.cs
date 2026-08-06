using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace PaginationSolution.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("TaxiTrips", Schema = "dbo")]
public class TaxiTrip
{
    [Key]
    public int Id { get; set; }
    public string Medallion { get; set; } = string.Empty;
    public string? HackLicense { get; set; }
    public DateTime? PickupDateTime { get; set; }
    public DateTime? DropoffDateTime { get; set; }
    public int? TripTimeInSecs { get; set; }
    public decimal? TripDistance { get; set; }
    public decimal? PickupLongitude { get; set; }
    public decimal? PickupLatitude { get; set; }
    public decimal? DropoffLongitude { get; set; }
    public decimal? DropoffLatitude { get; set; }
    public string? PaymentType { get; set; }
    public decimal? FareAmount { get; set; }
    public decimal? Surcharge { get; set; }
    public decimal? MtaTax { get; set; }
    public decimal? TipAmount { get; set; }
    public decimal? TollsAmount { get; set; }
    public decimal? TotalAmount { get; set; }
    
    //columns
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
}