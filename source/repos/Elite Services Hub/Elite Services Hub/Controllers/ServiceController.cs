using Elite_Services_Hub.Services.Interface.IService;
using Elite_Services_Hub.ViewModel;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ServiceController : ControllerBase
{
    private readonly IServiceService _service;

    public ServiceController(IServiceService service)
    {
        _service = service;
    }

    [HttpGet("GetServices")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllServicesAsync());
    }

    [HttpGet("GetServicesBy/{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetServiceByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("CreateServices")]
    public async Task<IActionResult> Create([FromBody] ServicesViewModel model)
    {
        model.ServiceId = Guid.NewGuid();
        var success = await _service.CreateServiceAsync(model);
        return success ? Ok("Created") : BadRequest("Failed");
    }

    [HttpPut("UpdateServicesBy/{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ServicesViewModel model)
    {
        var success = await _service.UpdateServiceAsync(id, model);
        return success ? Ok("Updated") : NotFound("Not Found");
    }

   [HttpPost("Upload-ImageIn Service")]
public async Task<IActionResult> UploadImage([FromForm] ServiceImageUploadViewModel vm)
{
    if (!ModelState.IsValid) return BadRequest(ModelState);

    var imageUrl = await _service.UploadImageAsync(vm.ServiceId, vm.ImageFile);

    return Ok(new { ImageUrl = imageUrl });
}



    [HttpPut("ApproveByAdmin By/{id}")]
    public async Task<IActionResult> Approve(Guid id, [FromQuery] Guid adminId, [FromQuery] string reason)
    {
        var success = await _service.ApproveServiceAsync(id, adminId, reason);
        return success ? Ok("Approved") : NotFound("Service not found");
    }

    [HttpDelete("DeleteServices By/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _service.DeleteServiceAsync(id);
        return success ? Ok("Deleted") : NotFound("Not Found");
    }
}
