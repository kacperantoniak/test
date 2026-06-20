using Kol.Data;
using Kol.DTOs;
using Kol.Entities;
using Kol.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Kol.Services
{
    public class OrdersService : IOrdersService
    {
        private readonly AppDbContext _context;

        public OrdersService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<OrderDTO?> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .Select(o => new OrderDTO 
                {
                    Id = o.Id,
                    CreatedAt = o.CreatedAt,
                    FulfilledAt = o.FulfilledAt,
                    Status = o.Status.Name,
                    Client = new ClientInfoDTO
                    {
                        FirstName = o.Client.FirstName,
                        LastName = o.Client.LastName
                    },
                    Products = o.ProductOrder.Select(p => new ProductInfoDTO
                    {
                        Name = p.Product.Name,
                        Price = p.Product.Price,
                        Amount = p.Amount
                    }).ToList()
                })
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                throw new NotFoundException();
            }

            return order;
        }

        //w jednej transakcji
        public async Task FulfillOrderAsync(int id, FulfillOrderDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.Orders
                    .Include(s => s.Status)
                    .FirstOrDefaultAsync(o => o.Id == id);
                if (order == null)
                {
                    throw new NotFoundException("Order not found.");
                }

                var status = await _context.Statuses.FirstOrDefaultAsync(s => s.Name.Equals(dto.StatusName));
                if (status == null)
                {
                    throw new NotFoundException("Status not found.");
                }

                if (order.FulfilledAt != null)
                {
                    throw new InvalidOperationException("Order is already fulfilled.");
                }

                order.Status.Name = status.Name;
                order.FulfilledAt = DateTime.Now;

                //usuwanie powiazanych produktów
                var productOrders = _context.ProductOrders
                    .Where(po => po.OrderId == id);
                _context.ProductOrders.RemoveRange(productOrders);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
