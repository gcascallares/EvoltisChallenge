using Application.DTOs;
using Application.Services.Interfaces;
using AutoMapper;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Commands.Users.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, UserDto>
    {
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        public DeleteUserCommandHandler(IMapper mapper, IUserService userService)
        {
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<UserDto> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var response = await _userService.Delete(request.Id, cancellationToken);
            return _mapper.Map<UserDto>(response);
        }
    }
}
