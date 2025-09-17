using dotnet_smk_telkom_2025.Dtos.Parameters;
using dotnet_smk_telkom_2025.Dtos.Results;
using dotnet_smk_telkom_2025.Infrastructure.Databases;
using dotnet_smk_telkom_2025.Infrastructure.Exceptions;
using dotnet_smk_telkom_2025.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smk_telkom_2025.Services;

public class AuthorService
{
    private readonly AuthorQueryRepository _authorQueryRepository;
    private readonly AuthorStoreRepository _authorStoreRepository;

    public AuthorService(AuthorQueryRepository authorQueryRepository, AuthorStoreRepository authorStoreRepository)
    {
        _authorQueryRepository = authorQueryRepository;
        _authorStoreRepository = authorStoreRepository;
    }

    public (IActionResult, List<AuthorResult>) GetAll()
    {
        var authors = _authorQueryRepository.FindAll();
        var results = AuthorResult.MapModels(authors);
        return (null, results)!;
    }

    public (IActionResult, AuthorResult) FindOneById(Guid id)
    {
        var author = _authorQueryRepository.FindOneById(id);
        if (author == null)
        {
            throw new NotFoundException("Author not found");
        }
        var result = new AuthorResult(author);
        return (null, result)!;
    }

    public (IActionResult, AuthorResult) Create(AuthorCreateParameter parameter)
    {
        var author = AuthorCreateParameter.ToModel(parameter);
        author = _authorStoreRepository.Create(author);

        var result = new AuthorResult(author);
        return (null, result)!;
    }

    public (IActionResult, AuthorResult) Update(Guid id, AuthorUpdateParameter parameter)
    {
        var author = _authorQueryRepository.FindOneById(id);
        if (author == null)
        {
            throw new NotFoundException("Author not found");
        }
        author = AuthorUpdateParameter.ToModel(author, parameter);
        author = _authorStoreRepository.UpdateById(id, author);

        var result = new AuthorResult(author);
        return (null, result)!;
    }

    public (IActionResult, AuthorResult) Delete(Guid id)
    {
        var author = _authorQueryRepository.FindOneById(id);
        if (author == null)
        {
            throw new NotFoundException("Author not found");
        }
        _authorStoreRepository.DeleteById(id);
        return (null, null)!;
    }
}
