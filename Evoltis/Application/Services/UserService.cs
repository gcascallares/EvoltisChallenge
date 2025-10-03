using Application.Common.Exceptions;
using Application.Services.Interfaces;
using Domain.Models;
using Evoltis.Application.Common.Interfaces;
using Evoltis.Application.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UserService(
                IGenericRepository<User> userRepository,
                IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<User> Add(User entity, CancellationToken cancellationToken)
        {
            try
            {
                await _userRepository.AddAsync(entity);
                await _unitOfWork.CommitAsync(cancellationToken);
                return entity;
            }
            catch (Exception ex)
            {
                throw new CreateUserException("Error creating user", ex);
            }
        }

        public async Task<User> Delete(int entityId, CancellationToken cancellationToken)
        {
            try
            {
                var userDb = await GetById(entityId);
                if (userDb == null) throw new GetUserException();
                _userRepository.Remove(userDb);
                _unitOfWork.Commit();
                return userDb;
            }
            catch (Exception ex)
            {
                throw new DeleteUserException("Error deleting user", ex);
            }
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            try
            {
                return await _userRepository.GetAllAsync(u => (u as User).Address);
            }
            catch (Exception ex)
            {
                throw new GetUserException("Error getting users", ex);
            }
        }

        public async Task<User> GetById(int entityId)
        {
            try
            {
                var userDb = await _userRepository.GetByIdAsync(entityId);
                if (userDb == null) throw new GetUserException();
                return userDb;
            }
            catch (Exception ex)
            {
                throw new GetUserException("Error getting users", ex);
            }
        }

        public async Task<User> Update(User entity, CancellationToken cancellationToken)
        {
            try
            {
                var userDb = await _userRepository.GetByIdAsync(entity.Id, u => (u as User).Address);
                if (userDb == null) throw new GetUserException();
                userDb.Name = entity.Name;
                userDb.Email = entity.Email;
                userDb.Updated = DateTime.UtcNow;
                if (entity.Address != null)
                {
                    if (userDb.Address != null)
                    {
                        userDb.Address.Street = entity.Address.Street;
                        userDb.Address.Number = entity.Address.Number;
                        userDb.Address.State = entity.Address.State;
                        userDb.Address.City = entity.Address.City;
                        userDb.Address.Updated = DateTime.UtcNow;
                    }
                    else
                    {
                        userDb.Address = new Address
                        {
                            Street = entity.Address.Street,
                            Number = entity.Address.Number,
                            City = entity.Address.City,
                            State = entity.Address.State,
                            UserId = userDb.Id,
                            Created = DateTime.UtcNow
                        };
                    }
                }
                _userRepository.Update(userDb);
                _unitOfWork.Commit();
                return userDb;
            }
            catch (Exception ex)
            {
                throw new UpdateUserException("Error updating users", ex);
            }

        }
    }
}
