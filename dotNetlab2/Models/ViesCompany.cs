using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace dotNetlab2.Models;
public class ViesCompany
{
    public int Id { get; set; }

    [JsonPropertyName("valid")]
    public bool IsValid { get; set; }

    [JsonPropertyName("name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [JsonPropertyName("vatNumber")]
    [MaxLength(32)]
    public string OrginalVatNumber { get; set; } = string.Empty;

    public int? CountryId { get; set; }

    public Country? Country { get; set; }

    public override string ToString()
    {
        return IsValid
            ? $"Company name: {Name}\nCompany address: {Address}\nVAT number: {OrginalVatNumber}"
            : "Invalid VAT number";
    }
}