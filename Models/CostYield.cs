using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarCRM.Models;

public class CostYield
{
    public int Id { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Cost { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Yield { get; set; }

    [Display(Name = "Service Record")]
    public int ServiceRecordId { get; set; }

    [Display(Name = "Service Date")]
    public DateTime ServiceDate { get; set; }

    [ValidateNever]
    public ServiceRecord ServiceRecord { get; set; } = null!;
}