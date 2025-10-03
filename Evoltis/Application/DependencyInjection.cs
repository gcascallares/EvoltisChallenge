using Application.Services;
using Application.Services.Interfaces;
using Application.Services.Interfaces.Generics;
using Domain.Models;
using Evoltis.Application.Common.Behaviours;
using Evoltis.Application.Repositories;
using Evoltis.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Evoltis.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestPerformanceBehaviour<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));


            services.AddTransient<IGenericRepository<User>, GenericRepository<User>>();
            services.AddTransient<IAdd<User>, UserService>();
            services.AddTransient<IUpdate<User>, UserService>();
            services.AddTransient<IDelete<User>, UserService>();
            services.AddTransient<IGet<User>, UserService>();
            services.AddTransient<IUserService, UserService>();

            return services;
        }
    }
}
