using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Authentication.DTOs
{
    public class LoginRequest
    {
        [Required]
        [Length(5,50)] 
        public string UserName { get; set; }

        [Required]
        [Length(8,20)]
        public string Password { get; set; }
    }
}
