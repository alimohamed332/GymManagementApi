using AutoMapper;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Auth;
using GymManagementApi.DTOs.Member;
using GymManagementApi.DTOs.Packages;
using GymManagementApi.DTOs.Payment;
using Humanizer;

namespace GymManagementApi.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<User, UserDto>();
            CreateMap<Package, PackageResponseDto>();
                

            CreateMap<PackageRequestDto,Package>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Member, MemberResponseDto>()
                .ForMember(dest => dest.MemberCode, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SubscriptionType, opt => opt.MapFrom(src => src.Package!.Name ?? string.Empty))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.SubscriptionStartDate))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.SubscriptionEndDate))
                .ForMember(dest => dest.Status, opt =>
                opt.MapFrom(src => src.ComputeStatus(DateOnly.FromDateTime(DateTime.UtcNow))));// src.SubscriptionEndDate >= DateOnly.FromDateTime(DateTime.UtcNow) ? MemberStatus.active : MemberStatus.expired ));

            CreateMap<MemberRequestDto, Member>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => Enum.Parse<Gender>(src.Gender)))
                .ForMember(dest => dest.SubscriptionStartDate, opt => opt.MapFrom(src => DateOnly.FromDateTime(DateTime.UtcNow)))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.SubscriptionEndDate, opt => opt.Ignore());

            CreateMap<Payment, PaymentResponseDto>()
                ;
        }
    }
}
