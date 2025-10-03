using Evoltis.Application.Common.Exceptions;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Application.Common.Utils
{
    public class ValidationExceptionUtil
    {
        public static string AddUser(ILogger logger, ValidationException ex)
        {
            string firstFailure = string.Join("", ex.Failures.FirstOrDefault().Value);
            string message;
            switch (firstFailure)
            {
                case "Name is required.":
                    message = "Name is required.";
                    break;
                case "Email is required.":
                    message = "Email is required.";
                    break;
                default:
                    message = "An unexpected error occurred. Please try again in a few moments.";
                    break;
            }

            logger.LogWarning(message, ex);
            return message;
        }
        public static string UpdateUser(ILogger logger, ValidationException ex)
        {
            string firstFailure = string.Join("", ex.Failures.FirstOrDefault().Value);
            string message;
            switch (firstFailure)
            {
                case "Name is required.":
                    message = "Name is required.";
                    break;
                case "Email is required.":
                    message = "Email is required.";
                    break;
                case "Street is required.":
                    message = "Street is required.";
                    break;
                case "Number is required.":
                    message = "Number is required.";
                    break;
                case "State is required.":
                    message = "State is required.";
                    break;
                case "City is required.":
                    message = "City is required.";
                    break;
                default:
                    message = "An unexpected error occurred. Please try again in a few moments.";
                    break;
            }

            logger.LogWarning(message, ex);
            return message;
        }
        public static string DeleteUser(ILogger logger, ValidationException ex)
        {
            string firstFailure = string.Join("", ex.Failures.FirstOrDefault().Value);
            string message;
            switch (firstFailure)
            {
                case "Id is required.":
                    message = "Id is required.";
                    break;
                default:
                    message = "An unexpected error occurred. Please try again in a few moments.";
                    break;
            }

            logger.LogWarning(message, ex);
            return message;
        }
    }
}
