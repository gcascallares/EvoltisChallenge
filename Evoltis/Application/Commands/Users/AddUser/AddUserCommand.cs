using Application.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Commands.Users.AddUser
{
    public class AddUserCommand : IRequest<UserDto>
    {
        /// <summary>
        /// Full name of the user.
        /// </summary>
        [Required]
        public string Name { get; set; }
        /// <summary>
        /// Email address of the user.
        /// </summary>
        [Required]
        public string Email { get; set; }
    }
}
