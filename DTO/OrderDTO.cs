using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record OrderDTOResponse(int Id, int UserId, decimal Sum, ICollection<OrderItemDTOResponse> OrderItems);
    public record OrderDTORequest(int UserId, DateTime Date, decimal Sum, ICollection<OrderItemDTORequest> OrderItems);

    public record OrderItemDTORequest(int ProductId, int Quantity);
    public record OrderItemDTOResponse(string ProductName, int Quantity);

}
