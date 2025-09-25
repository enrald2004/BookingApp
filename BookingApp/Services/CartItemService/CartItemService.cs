using AutoMapper;
using BookingApp.DBContext;
using BookingApp.DTOs.CartItemDto;
using BookingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Services.CartItemService
{
    public class CartItemService : ICartItemService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CartItemService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CartItemDto> GetCartItemByIdAsync(int id)
        {
            var cartItem = await _context.CartItems
                                         .Include(c => c.Product) // për të marrë edhe produktin
                                         .FirstOrDefaultAsync(c => c.Id == id);

            return _mapper.Map<CartItemDto>(cartItem);
        }

        public async Task<IEnumerable<CartItemDto>> GetAllCartItemsAsync()
        {
            var cartItems = await _context.CartItems
                                          .Include(c => c.Product)
                                          .ToListAsync();

            return _mapper.Map<IEnumerable<CartItemDto>>(cartItems);
        }

        public async Task<CartItemDto> CreateCartItemAsync(CartItemDto cartItemDto)
        {
            var cartItem = _mapper.Map<CartItem>(cartItemDto);
            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();

            // pasi ruhet, ngarko edhe produktin e lidhur
            await _context.Entry(cartItem).Reference(c => c.Product).LoadAsync();

            return _mapper.Map<CartItemDto>(cartItem);
        }

        public async Task<CartItemDto> UpdateCartItemAsync(int id, CartItemDto cartItemDto)
        {
            var existingCartItem = await _context.CartItems
                                                 .Include(c => c.Product)
                                                 .FirstOrDefaultAsync(c => c.Id == id);

            if (existingCartItem == null) return null;

            _mapper.Map(cartItemDto, existingCartItem);
            await _context.SaveChangesAsync();

            return _mapper.Map<CartItemDto>(existingCartItem);
        }

        public async Task<bool> DeleteCartItemAsync(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null) return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CartItemDto>> GetCartItemsByUserIdAsync(int userId)
        {
            var cartItems = await _context.CartItems
                                          .Include(c => c.Product)
                                          .Where(ci => ci.UserId == userId)
                                          .ToListAsync();

            return _mapper.Map<IEnumerable<CartItemDto>>(cartItems);
        }

        public async Task<int> GetCartItemCountByUserIdAsync(int userId)
        {
            return await _context.CartItems.CountAsync(ci => ci.UserId == userId);
        }
    }
}
