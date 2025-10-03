using Application.Commands.Users.AddUser;
using Application.Commands.Users.UpdateUser;
using Application.DTOs;
using AutoMapper;
using Domain.Models;

namespace Evoltis.Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>()
                .ReverseMap();
            CreateMap<User, AddUserCommand>()
                .ReverseMap();
            CreateMap<User, UpdateUserCommand>()
                .ReverseMap();
            CreateMap<Address, AddressDto>()
                .ReverseMap();
        }
    }
}