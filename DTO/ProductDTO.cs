using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record ProductDTO(int Id,string ProductName, decimal Price, string CategoryName, string Description);

}
