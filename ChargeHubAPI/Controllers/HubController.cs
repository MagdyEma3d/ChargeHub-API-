using ChargeHubAPI.Application.Contracts.Requests;
using ChargeHubAPI.Application.Contracts.Responses;
using ChargeHubAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ChargeHubAPI.Controllers;

[ApiController]
[Route("api/hub")]
public class HubController : ControllerBase
{
    private readonly IUserService _userService;

    public HubController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("update-position")]
    [SwaggerOperation(
        Summary = "Update Status Position",
        Description = """
            Layer: API + Application.
            Request JSON Example:
            {
              "identecation": "84219932",
              "status_position": {
                "north": 30.5,
                "east": 15.25,
                "south": 10.75,
                "west": 5
              }
            }
            Response JSON Example:
            {
              "success": true,
              "message": "Position updated"
            }
            """)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePosition([FromBody] UpdateStatusPositionRequest request, CancellationToken cancellationToken)
    {
        // Layer: API + Application
        var response = await _userService.UpdateStatusPositionAsync(request, cancellationToken);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [HttpPost("identification-status")]
    [SwaggerOperation(
        Summary = "Update Identification Status",
        Description = """
            Layer: API + Application.
            Request JSON Example:
            {
              "identecation": "84219932",
              "status_identification": true
            }
            Response JSON Example:
            {
              "message": "Identification status updated",
              "status": true
            }
            """)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateIdentificationStatus([FromBody] UpdateIdentificationStatusRequest request, CancellationToken cancellationToken)
    {
        var response = await _userService.UpdateIdentificationStatusAsync(request, cancellationToken);
        return response.Success ? Ok(new { message = response.Message, status = response.Success }) : NotFound(new { message = response.Message, status = response.Success });
    }

    [HttpPost("position-status")]
    [SwaggerOperation(
        Summary = "Update Position Status",
        Description = """
            Layer: API + Application.
            Request JSON Example:
            {
              "identecation": "84219932",
              "status_position": true
            }
            Response JSON Example:
            {
              "message": "Position status updated",
              "status": true
            }
            """)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePositionStatus([FromBody] UpdatePositionStatusRequest request, CancellationToken cancellationToken)
    {
        var response = await _userService.UpdatePositionStatusAsync(request, cancellationToken);
        return response.Success ? Ok(new { message = response.Message, status = response.Success }) : NotFound(new { message = response.Message, status = response.Success });
    }

    [HttpPost("car-identification")]
    [SwaggerOperation(
        Summary = "Update Car Identification Status",
        Description = """
            Layer: API + Application.
            Request JSON Example:
            {
              "identecation": "84219932",
              "is_car_detected": true
            }
            Response JSON Example:
            {
              "message": "Car identification status updated",
              "status": true
            }
            """)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StandardResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCarIdentification([FromBody] UpdateCarIdentificationRequest request, CancellationToken cancellationToken)
    {
        var response = await _userService.UpdateCarIdentificationAsync(request, cancellationToken);
        return response.Success ? Ok(new { message = response.Message, status = response.Success }) : NotFound(new { message = response.Message, status = response.Success });
    }

    [HttpGet("check-all-status/{identecation}")]
    [SwaggerOperation(
        Summary = "Check All Status",
        Description = """
            Layer: API + Application.
            Response JSON Example:
            {
              "identecation": "84219932",
              "status_identification": true,
              "status_position": true,
              "status_car_identification": true,
              "all_true": true,
              "message": "All systems are ready."
            }
            """)]
    [ProducesResponseType(typeof(CheckAllStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckAllStatus(string identecation, CancellationToken cancellationToken)
    {
        var response = await _userService.CheckAllStatusAsync(identecation, cancellationToken);
        return response is not null ? Ok(response) : NotFound();
    }
}



