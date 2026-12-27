using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace AliArshadPro.ApplicationManager.Common.Models.Requests;

public class Request
{
    [FromQuery(Name = "page_number")]
    [Required]
    public uint PageNumber { get; set; } = 1;

    [FromQuery(Name = "page_size")]
    [Required]
    public uint PageSize { get; set; } = 10;

    [FromQuery(Name = "search")]
    public string? Search { get; set; } = null;

    [FromQuery(Name = "sort_by")]
    public string? SortBy { get; set; } = null;

    [FromQuery(Name = "order")]
    public string? Order { get; set; } = null;
}