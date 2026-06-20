using Kol.DTOs;

namespace Kol.Services
{
    public interface IOrdersService
    {
        Task<OrderDTO?> GetOrderByIdAsync(int id);
        Task FulfillOrderAsync(int id, FulfillOrderDTO dto);
    }
}
