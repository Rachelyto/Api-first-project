using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record UserDTOResponse(int Id, string FirstName, string LastName, string Email);
    public record UserDTORequest([Required] string FirstName, [Required] string LastName, [EmailAddress] string Email, [Required] string Password);

}
