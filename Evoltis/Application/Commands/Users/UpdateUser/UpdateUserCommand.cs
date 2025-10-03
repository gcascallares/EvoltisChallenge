using Application.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Commands.Users.UpdateUser
{
    public class UpdateUserCommand : IRequest<UserDto>
    {
        /// <summary>
        /// Id of the user to update.
        /// </summary>
        public int Id { get; set; }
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
        public AddressDto? Address { get; set; }
    }
}
