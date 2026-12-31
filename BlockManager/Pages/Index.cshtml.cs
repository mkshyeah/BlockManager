using BlockManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public int MembersCount { get; set; }
    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task OnGet()
    {
        MembersCount = await _context.Users.CountAsync();
    }
}