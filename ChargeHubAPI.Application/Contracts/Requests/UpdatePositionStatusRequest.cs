using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ChargeHubAPI.Application.Contracts.Requests;

public class UpdatePositionStatusRequest
{
    [Required]
    [JsonPropertyName("identecation")]
    public string Identecation { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("status_position")]
    public bool StatusPosition { get; set; }
}

