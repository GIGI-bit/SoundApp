using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IdentityServices.Core.Entities;

namespace IdentityServices.Models
{
    public class User:IEntity
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string? Image { get; set; }
        public bool? IsOnline { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string PasswordHash { get; set; }
    }
}
