using System.Net;
using dotnet_smk_telkom_2025.Dtos.Parameters;
using dotnet_smk_telkom_2025.Dtos.Results;
using dotnet_smk_telkom_2025.Infrastructure.Dtos;
using dotnet_smk_telkom_2025.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smk_telkom_2025.Controllers;

[ApiController]
[Route("authors")]
public class AuthorController : ControllerBase
{
    private readonly ILogger<AuthorController> _logger;
    private readonly AuthorService _authorService;

    public AuthorController(
        ILogger<AuthorController> logger,
        AuthorService authorService
    )
    {
        _logger = logger;
        _authorService = authorService;
    }

    [HttpGet]
    public ApiResponse GetAll()
    {
        var (_, results) = _authorService.GetAll();
        return new ApiResponseList<AuthorResult>(results);
    }

    [HttpGet("{id}")]
    public ApiResponse FindOneById(Guid id)
    {
        var (_, result) = _authorService.FindOneById(id);
        return new ApiResponseData<AuthorResult>(result);
    }

    [HttpPost]
    public ApiResponse Create([FromBody] AuthorCreateParameter parameter)
    {
        var (_, result) = _authorService.Create(parameter);
        return new ApiResponseData<AuthorResult>(result, HttpStatusCode.Created);
    }

    [HttpPatch("{id}")]
    public ApiResponse Update(Guid id, [FromBody] AuthorUpdateParameter parameter)
    {
        var (_, result) = _authorService.Update(id, parameter);
        return new ApiResponseData<AuthorResult>(result);
    }

    [HttpDelete("{id}")]
    public ApiResponse Delete(Guid id)
    {
        _authorService.Delete(id);
        return new ApiResponseData<AuthorResult>(null!);
    }
}

