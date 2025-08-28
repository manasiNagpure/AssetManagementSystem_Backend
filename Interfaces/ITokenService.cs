using AssetManagementSystem.Models.DTOs;
using System.Threading.Tasks;

namespace AssetManagementSystem.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateToken(EmployeeDTO user);
    }
}
