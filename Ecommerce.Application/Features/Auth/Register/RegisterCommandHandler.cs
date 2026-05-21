using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Features.Auth.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        public RegisterCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork = null)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var existingUser =
                await _userRepository.GetByEmailAsync(
                    request.Email);

            if (existingUser is not null)
                throw new Exception("Email already exists.");

            var passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    request.Password);

            var user = new User(
                request.FirstName,
                request.LastName,
                request.Email,
                passwordHash);

            await _userRepository.AddAsync(user);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return user.Id;
        }
    }
}
