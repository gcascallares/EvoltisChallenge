using Application.DTOs;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Application.Commands.Users.DeleteUser
{
    public class DeleteUserCommand : IRequest<UserDto>
    {
        /// <summary>
        /// Id of the user to delete.
        /// </summary>
        [Required]
        public int Id { get; set; }
    }
}
