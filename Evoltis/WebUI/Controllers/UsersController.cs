using Application.Commands.Users.AddUser;
using Application.Commands.Users.DeleteUser;
using Application.Commands.Users.UpdateUser;
using Application.Common.Utils;
using Application.DTOs;
using Application.Queries.Users.GetUserByConditions;
using Evoltis.Application.Common.Exceptions;
using Evoltis.WebUI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    public class UsersController : ApiController
    {
        private readonly ILogger<UsersController> _logger;

        public UsersController(ILogger<UsersController> logger)
        {
            _logger = logger;
        }
        /// <summary>
        /// Create new user.
        /// </summary>
        /// <param name="command">Data of the user to be created</param>
        /// <response code="200">Result of the operation</response>
        /// <response code="400">Unexpected error</response> 
        /// <response code="409">Validation error</response> 
        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddUser(AddUserCommand command)
        {
            try
            {
                return Ok(await Mediator.Send(command));
            }
            catch (ValidationException ex)
            {
                string message = ValidationExceptionUtil.AddUser(_logger, ex);
                _logger.LogWarning(message);
                return Conflict(new ErrorDto
                {
                    Code = "Validation error",
                    Message = message
                });
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogWarning(string.Format(message, ex));
                return BadRequest(new ErrorDto
                {
                    Code = "Error creating user",
                    Message = message
                });
            }
        }
        /// <summary>
        /// Update user.
        /// </summary>
        /// <param name="command">Data of the user to be updated</param>
        /// <response code="200">Result of the operation</response>
        /// <response code="400">Unexpected error</response> 
        /// <response code="409">Validation error</response> 
        [HttpPut]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
        [Route("{id}")]
        public async Task<IActionResult> UpdateUser(UpdateUserCommand command)
        {
            try
            {
                return Ok(await Mediator.Send(command));
            }
            catch (ValidationException ex)
            {
                string message = ValidationExceptionUtil.UpdateUser(_logger, ex);
                _logger.LogWarning(message);
                return Conflict(new ErrorDto
                {
                    Code = "Validation error",
                    Message = message
                });
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogWarning(string.Format(message, ex));
                return BadRequest(new ErrorDto
                {
                    Code = "Error updating user",
                    Message = message
                });
            }
        }
        /// <summary>
        /// Id user to delete.
        /// </summary>
        /// <param name="id">Id of the user to be deleted</param>
        /// <response code="204">Result of the operation</response>
        /// <response code="400">Unexpected error</response> 
        /// <response code="404">User not found</response> 
        /// <response code="409">Validation error</response> 
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
        [Route("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var user = await Mediator.Send(new DeleteUserCommand { Id = id });
                if (user == null)
                    return NotFound();
                return NoContent();
            }
            catch (ValidationException ex)
            {
                string message = ValidationExceptionUtil.DeleteUser(_logger, ex);
                _logger.LogWarning(message);
                return Conflict(new ErrorDto
                {
                    Code = "Validation error",
                    Message = message
                });
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogWarning(string.Format(message, ex));
                return BadRequest(new ErrorDto
                {
                    Code = "Error deleting user",
                    Message = message
                });
            }
        }
        /// <summary>
        /// Get User by Name, State or City.
        /// </summary>
        /// <param name="query">Data of the user to be search</param>
        /// <response code="200">Result of the operation</response>
        /// <response code="400">Unexpected error</response> 
        /// <response code="409">Validation error</response> 
        [HttpGet]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUsersByConditions([FromQuery] GetUserByConditionsQuery query)
        {
            try
            {
                return Ok(await Mediator.Send(query));
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogWarning(string.Format(message, ex));
                return BadRequest(new ErrorDto
                {
                    Code = "Error getting user",
                    Message = message
                });
            }
        }
    }
}
