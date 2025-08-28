using AutoMapper;
using AssetManagementSystem.Models;
using AssetManagementSystem.Models.DTOs;

namespace AssetManagementSystem.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Asset mappings
            CreateMap<Asset, AssetDTO>().ReverseMap();

            // Asset allocation
            CreateMap<AssetAllocation, AssetAllocationDTO>().ReverseMap();

            // Service request
            CreateMap<ServiceRequest, ServiceRequestDTO>().ReverseMap();

            // Audit request
            CreateMap<AuditRequest, AuditRequestDTO>().ReverseMap();

            // Category
            CreateMap<AssetCategory, AssetCategoryDTO>().ReverseMap();

            // Issue type
            CreateMap<IssueType, IssueTypeDTO>().ReverseMap();

            // Employee user DTO
            CreateMap<Employee, EmployeeDTO>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User != null ? src.User.Username : ""));
        }
    }
}
