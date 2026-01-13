using CoreDesk.Shared.DTOs;

namespace CoreDesk.Server.Services;

public interface ILeaveService
{
    Task<LeaveBalanceDto> GetBalanceAsync(string employeeId, int year);
    Task ApproveAsync(int requestId, string reviewerId);
    Task RejectAsync(int requestId, string reviewerId);
}
