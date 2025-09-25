using BookingApp.DTOs.CartItemDto; // që të njihet CartItemDto

namespace BookingApp.Services.CartItemService
{
    public interface ICartItemService
    {
        Task<CartItemDto> GetCartItemByIdAsync(int id);
        Task<IEnumerable<CartItemDto>> GetAllCartItemsAsync();
        Task<CartItemDto> CreateCartItemAsync(CartItemDto cartItemDto);
        Task<CartItemDto> UpdateCartItemAsync(int id, CartItemDto cartItemDto);
        Task<bool> DeleteCartItemAsync(int id);
        Task<IEnumerable<CartItemDto>> GetCartItemsByUserIdAsync(int userId);
        Task<int> GetCartItemCountByUserIdAsync(int userId);
    }
}
