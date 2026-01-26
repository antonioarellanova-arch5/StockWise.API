using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Application.Features.Users.Commands
{
    public class RegisterRequest : IRequest<bool>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Role { get; set; }
        public string FullName { get; set; } = string.Empty;

        [EmailAddress] 
        public string Email { get; set; } = string.Empty;
    }
}


