using BookingApp.DTOs.CartItemDto;
using BookingApp.Services.CartItemService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllCartItems()
        {
            var cartItems = await _cartItemService.GetAllCartItemsAsync();
            return Ok(cartItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCartItemById(int id)
        {
            var cartItem = await _cartItemService.GetCartItemByIdAsync(id);
            if (cartItem == null) return NotFound("Cart item not found");
            return Ok(cartItem);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetCartItemsForCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var cartItems = await _cartItemService.GetCartItemsByUserIdAsync(userId);

            return Ok(cartItems);
        }

        [HttpGet("user/count")]
        public async Task<IActionResult> GetCartItemCountForCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var count = await _cartItemService.GetCartItemCountByUserIdAsync(userId);

            return Ok(new { UserId = userId, CartItemCount = count });
        }

        [HttpPost]
        public async Task<IActionResult> CreateCartItem(CartItemDto cartItemDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdCartItem = await _cartItemService.CreateCartItemAsync(cartItemDto);

            return CreatedAtAction(nameof(GetCartItemById),
                                   new { id = createdCartItem.Id },
                                   createdCartItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, CartItemDto cartItemDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updatedCartItem = await _cartItemService.UpdateCartItemAsync(id, cartItemDto);
            if (updatedCartItem == null) return NotFound("Cart item not found");

            return Ok(updatedCartItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var deleted = await _cartItemService.DeleteCartItemAsync(id);
            if (!deleted) return NotFound("Cart item not found");

            return NoContent();
        }
    }
}
