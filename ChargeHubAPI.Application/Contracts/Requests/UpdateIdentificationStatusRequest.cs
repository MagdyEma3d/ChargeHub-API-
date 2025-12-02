using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ChargeHubAPI.Application.Contracts.Requests;

public class UpdateIdentificationStatusRequest
{
    [Required]
    [JsonPropertyName("identecation")]
    public string Identecation { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("status_identification")]
    public bool StatusIdentification { get; set; }
}

