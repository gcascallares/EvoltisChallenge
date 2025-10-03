using Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace Application.Queries.Users.GetUserByConditions
{
    public class GetUserByConditionsQuery : IRequest<List<UserDto>>
    {
        /// <summary>
        /// Name of the user to filter by.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// State of the user to filter by.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// City of the user to filter by.
        /// </summary>
        public string City { get; set; }
    }
}
