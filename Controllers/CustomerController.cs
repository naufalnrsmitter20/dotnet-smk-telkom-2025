using System.Net;
using System.Threading.Tasks;
using dotnet_smk_telkom_2025.Dtos.Parameters;
using dotnet_smk_telkom_2025.Dtos.Results;
using dotnet_smk_telkom_2025.Infrastructure.Dtos;
using dotnet_smk_telkom_2025.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smk_telkom_2025.Controllers;

[ApiController]
[Route("customers")]
public class CustomerController : ControllerBase
{
    private readonly ILogger<CustomerController> _logger;
    private readonly CustomerService _customerService;

    public CustomerController(
        ILogger<CustomerController> logger,
        CustomerService customerService
    )
    {
        _logger = logger;
        _customerService = customerService;
    }

    [HttpGet]
    public ApiResponse GetAll()
    {
        var (_, results) = _customerService.GetAll();
        return new ApiResponseList<CustomerResult>(results);
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse> FindOneById(Guid id)
    {
        var (_, result) = await _customerService.FindOneById(id);
        return new ApiResponseData<CustomerResult>(result);
    }

    [HttpPost]
    public ApiResponse Create([FromBody] CustomerCreateParameter parameter)
    {
        var (_, result) = _customerService.Create(parameter);
        return new ApiResponseData<CustomerResult>(result, HttpStatusCode.Created);
    }

    [HttpPatch("{id}")]
    public async Task<ApiResponse> Update(Guid id, [FromBody] CustomerUpdateParameter parameter)
    {
        var (_, result) = await _customerService.Update(id, parameter);
        return new ApiResponseData<CustomerResult>(result);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(Guid id)
    {
        await _customerService.Delete(id);
        return new ApiResponseData<CustomerResult>(null!);
    }
}
