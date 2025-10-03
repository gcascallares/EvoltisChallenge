using Application.DTOs;
using Application.Services.Interfaces;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Queries.Users.GetUserByConditions
{
    public class GetUserByConditionsQueryHandler : IRequestHandler<GetUserByConditionsQuery, List<UserDto>>
    {
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        public GetUserByConditionsQueryHandler(IMapper mapper, IUserService userService)
        {
            _mapper = mapper;
            _userService = userService;
        }
        public async Task<List<UserDto>> Handle(GetUserByConditionsQuery request, CancellationToken cancellationToken)
        {
            var users = await _userService.GetAll();

            if (!string.IsNullOrWhiteSpace(request.Name))
                users = users.Where(u => u.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(request.State))
                users = users.Where(u => u.Address != null &&
                                         u.Address.State.Equals(request.State, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(request.City))
                users = users.Where(u => u.Address != null &&
                                         u.Address.City.Equals(request.City, StringComparison.OrdinalIgnoreCase));

            return _mapper.Map<List<UserDto>>(users.ToList());
        }
    }
}
