using MediatR;
using Microsoft.AspNetCore.Identity;
using StockWise.Domain.Entities;
using StockWise.Domain.Entities.Enums;
using StockWise.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Application.Features.Users.Commands
{
    public class RegisterHandler : IRequestHandler<RegisterRequest, bool>
    {
        private readonly StockWiseDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public RegisterHandler(StockWiseDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> Handle(RegisterRequest request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FullName = request.FullName,
                Role = (UserRole)request.Role,
                IsActive = true
            };

            // AQUÍ SE CREA EL HASH REAL
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}