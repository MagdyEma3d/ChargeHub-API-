using System.Text.Json.Serialization;

namespace ChargeHubAPI.Application.Contracts.Responses;

public class CheckAllStatusResponse
{
    [JsonPropertyName("identecation")]
    public string Identecation { get; set; } = string.Empty;

    [JsonPropertyName("status_identification")]
    public bool StatusIdentification { get; set; }

    [JsonPropertyName("status_position")]
    public bool StatusPosition { get; set; }

    [JsonPropertyName("status_car_identification")]
    public bool StatusCarIdentification { get; set; }

    [JsonPropertyName("all_true")]
    public bool AllTrue { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

