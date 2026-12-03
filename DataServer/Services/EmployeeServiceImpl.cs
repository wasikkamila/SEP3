using DataServer.Entities;
using DataServer.Grpc;
using DataServer.Repositories;
using Grpc.Core;


namespace DataServer.Services;

public class EmployeeServiceImpl : EmployeeService.EmployeeServiceBase
{
    private readonly IEmployeeRepository repository;
    
    public EmployeeServiceImpl(IEmployeeRepository repository)
    {
        this.repository = repository;
    }
    
    //send the employee's password (hash) and role to Java
    public override async Task<EmployeeReply> GetByUsername(
        GetByUsernameRequest request,
        ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                "Username is required"));
        }

        Employee? employee =
            await repository.GetByUsernameAsync(request.Username.Trim());

        if (employee == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound,
                "Employee not found"));
        }

        return new EmployeeReply
        {
            Id = employee.Id,
            Username = employee.Username,
            PasswordHash = employee.PasswordHash,
            Role = ToGrpcRole(employee.Role),
        };
    }

    public override async Task<VerifyLoginResponse> VerifyLogin(
        VerifyLoginRequest request, ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrEmpty(request.Password))
        {
            return new VerifyLoginResponse { Authenticated = false };
        }

        Employee? employee =
            await repository.GetByUsernameAsync(request.Username.Trim());

        if (employee == null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
        {
            return new VerifyLoginResponse { Authenticated = false };
        }

        return new VerifyLoginResponse
        {
            Authenticated = true,
            EmployeeId = employee.Id,
            Username = employee.Username,
            Role = ToGrpcRole(employee.Role)
        };
    }
    
    private static DataServer.Grpc.Role ToGrpcRole(DataServer.Entities.Role role) => role switch
    {
        DataServer.Entities.Role.WarehouseWorker => DataServer.Grpc.Role.WarehouseWorker,
        DataServer.Entities.Role.DispatchManager => DataServer.Grpc.Role.DispatchManager,
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}