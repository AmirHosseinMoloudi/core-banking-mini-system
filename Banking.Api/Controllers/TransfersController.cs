using Banking.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Banking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _transferService;
    private readonly IConfiguration _config;

    public TransfersController(ITransferService transferService, IConfiguration config)
    {
        _transferService = transferService;
        _config = config;
    }

    [HttpPost("token")]
    [AllowAnonymous]
    public IActionResult GenerateTestToken([FromBody] LoginRequest request)
    {
        if (request.Username != "admin" || request.Password != "Bank@1234")
            return Unauthorized("نام کاربری یا رمز عبور اشتباه است.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: new[] { new Claim(ClaimTypes.Name, request.Username), new Claim(ClaimTypes.Role, "Teller") },
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Transfer([FromBody] TransferRequestDto dto)
    {
        var result = await _transferService.ExecuteTransferAsync(
            dto.FromAccount, dto.ToAccount, dto.Amount, dto.TransferType);

        return Ok(new { Success = true, Data = result });
    }

    [HttpGet("statement/{accountNumber}")]
    [Authorize]
    public async Task<IActionResult> GetStatement(string accountNumber)
    {
        var logs = await _transferService.GetAccountStatementAsync(accountNumber);
        return Ok(new { Success = true, Data = logs });
    }
}

public record LoginRequest(string Username, string Password);

public record TransferRequestDto(
    [Required, RegularExpression(@"^\d{10,16}$")] string FromAccount,
    [Required, RegularExpression(@"^\d{10,16}$")] string ToAccount,
    [Range(1000, 500000000)] decimal Amount,
    [Required] string TransferType
);