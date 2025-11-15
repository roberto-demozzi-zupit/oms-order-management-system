using AutoMapper;
using OrderManagement.API.DTOs;
using OrderManagement.API.Models;
using OrderManagement.API.Repositories.Interfaces;

namespace OrderManagement.API.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> GetOrderByIdAsync(Guid id);
    Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto, string userId);
    Task<OrderDto?> UpdateOrderAsync(Guid id, UpdateOrderDto updateOrderDto);
    Task<bool> DeleteOrderAsync(Guid id);
    Task<OrderDto?> AssignOrderAsync(Guid id, string assignedToUserId);
    Task<OrderDto?> UpdateOrderStatusAsync(Guid id, string status);
}

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<OrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetOrdersWithCommentsAsync();
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid id)
    {
        var order = await _unitOfWork.Orders.GetOrderWithCommentsAsync(id);
        return order != null ? _mapper.Map<OrderDto>(order) : null;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto, string userId)
    {
        var order = _mapper.Map<Order>(createOrderDto);
        order.Id = Guid.NewGuid();
        order.CreateDate = DateTime.UtcNow;
        order.Status = "New";
        order.AssignedToUserId = userId; // Initially assign to creator
        
        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} created by user {UserId}", order.Id, userId);
        
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> UpdateOrderAsync(Guid id, UpdateOrderDto updateOrderDto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return null;

        _mapper.Map(updateOrderDto, order);
        
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} updated", order.Id);
        
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<bool> DeleteOrderAsync(Guid id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return false;

        await _unitOfWork.Orders.DeleteAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} deleted", id);
        
        return true;
    }

    public async Task<OrderDto?> AssignOrderAsync(Guid id, string assignedToUserId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return null;

        order.AssignedToUserId = assignedToUserId;
        
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} assigned to user {UserId}", id, assignedToUserId);
        
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> UpdateOrderStatusAsync(Guid id, string status)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return null;

        order.Status = status;
        
        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation("Order {OrderId} status updated to {Status}", id, status);
        
        return _mapper.Map<OrderDto>(order);
    }
}
