using CoreDesk.Shared.Models;

namespace CoreDesk.Server.Services;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(Employee user);
}
