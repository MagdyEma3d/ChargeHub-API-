using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ChargeHubAPI.Application.Contracts.Requests;

public class UpdateCarIdentificationRequest
{
    [Required]
    [JsonPropertyName("identecation")]
    public string Identecation { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("is_car_detected")]
    public bool IsCarDetected { get; set; }
}

