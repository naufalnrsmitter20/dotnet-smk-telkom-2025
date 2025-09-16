using dotnet_smk_telkom_2025.Dtos.Parameters;
using dotnet_smk_telkom_2025.Dtos.Results;
using dotnet_smk_telkom_2025.Infrastructure.Exceptions;
using dotnet_smk_telkom_2025.Infrastructure.Shared;
using dotnet_smk_telkom_2025.Models;
using dotnet_smk_telkom_2025.Repositories;
using BC = BCrypt.Net.BCrypt;

namespace dotnet_smk_telkom_2025.Services;

public class AuthService
{
    private readonly AuthUtil _authUtil;
    private readonly CustomerQueryRepository _customerQueryRepository;
    private readonly IConfiguration _config;

    public AuthService(
      AuthUtil authUtil,
      CustomerQueryRepository customerQueryRepository,
      IConfiguration config
    )
    {
        _authUtil = authUtil;
        _customerQueryRepository = customerQueryRepository;
        _config = config;
    }

    public async Task<AuthLoginResult> Login(
      AuthLoginParameter parameter
    )
    {
        var customer = await _customerQueryRepository.FindOneByEmail(parameter.Email);
        if (customer == null)
        {
            throw new UnAuthenticatedException("Email or password is invalid");
        }

        var isPasswordValid = BC.Verify(parameter.Password, customer.Password);
        if (!isPasswordValid)
        {
            throw new UnAuthenticatedException("Email or password is invalid");
        }

        var token = _authUtil.GenerateJwtToken(
          _config["JWTSetting:Secret"]!,
          _authUtil.GenerateJWTClaimInfo(customer)
        );

        return new AuthLoginResult(token);
    }

    public async Task<CustomerResult> LoginByToken(
      string token
    )
    {
        var result = _authUtil.GetUserLogged<CustomerResult>(token);

        // Get Updated User from database
        var updatedCustomer = await _customerQueryRepository.FindOneById(result.CustomerId);
        return new CustomerResult(updatedCustomer!);
    }
}