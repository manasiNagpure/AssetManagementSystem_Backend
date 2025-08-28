using AssetManagementSystem.Models.DTOs;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface IAuthService
    {
        Task<EmployeeDTO> Register(RegisterRequestDTO request);
        Task<string> Login(LoginRequestDTO request);
    }
}
