
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Maple_Cart_Application.Models;
using Maple_Cart_Application.Data;

public class CartItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CARTITEMS
    public async Task<IActionResult> Index()    
    {

        var cartItems = _context.CartItems
        .Include(c => c.Product);
        return View(await _context.CartItems.ToListAsync());
    }

    // GET: CARTITEMS/Details/5
    public async Task<IActionResult> Details(int? cartitemid)
    {
        if (cartitemid == null)
        {
            return NotFound();
        }

        var cartitem = await _context.CartItems
            .FirstOrDefaultAsync(m => m.CartItemId == cartitemid);
        if (cartitem == null)
        {
            return NotFound();
        }

        return View(cartitem);
    }

    // GET: CARTITEMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CARTITEMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CartItemId,CustomerId,ProductId,Quantity,Customer,Product")] CartItem cartitem)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cartitem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cartitem);
    }

    // GET: CARTITEMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cartitem = await _context.CartItems.FindAsync(id);
        if (cartitem == null)
        {
            return NotFound();
        }
        return View(cartitem);
    }

    // POST: CARTITEMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? cartitemid, [Bind("CartItemId,CustomerId,ProductId,Quantity,Customer,Product")] CartItem cartitem)
    {
        if (cartitemid != cartitem.CartItemId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cartitem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CartItemExists(cartitem.CartItemId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(cartitem);
    }

    // GET: CARTITEMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cartitem = await _context.CartItems
            .FirstOrDefaultAsync(m => m.CartItemId == id);
        if (cartitem == null)
        {
            return NotFound();
        }

        return View(cartitem);
    }

    // POST: CARTITEMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? cartitemid)
    {
        var cartitem = await _context.CartItems.FindAsync(cartitemid);
        if (cartitem != null)
        {
            _context.CartItems.Remove(cartitem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CartItemExists(int? cartitemid)
    {
        return _context.CartItems.Any(e => e.CartItemId == cartitemid);
    }

    public async Task<IActionResult> AddToCart(int id)
    {
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.ProductId == id);

        if (cartItem == null)
        {
            cartItem = new CartItem
            {
                ProductId = id,
                Quantity = 1,

                // Temporary value
                CustomerId = 1
            };

            _context.CartItems.Add(cartItem);
        }
        else
        {
            cartItem.Quantity++;
            _context.CartItems.Update(cartItem);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}

