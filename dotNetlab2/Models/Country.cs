
using System.ComponentModel.DataAnnotations;

namespace dotNetlab2.Models;

public class Country
{
    public int Id { get; set; }

    [MaxLength(4)]
    public string Code { get; set; } = string.Empty;
    
    public List<ViesCompany> Companies { get; set; } = new();
}