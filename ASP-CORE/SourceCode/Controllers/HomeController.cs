using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241026283_NguyenThiHoaiThuong.Data;
using _31241026283_NguyenThiHoaiThuong.Models;

namespace _31241026283_NguyenThiHoaiThuong.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            // 4-6 phim có điểm đánh giá cao nhất (Featured / Top Rated)
            FeaturedMovies = await _context.Movies
                .Include(m => m.GenreObj)
                .OrderByDescending(m => m.Rated)
                .Take(6)
                .ToListAsync(),

            // 6 phim mới cập nhật nhất (Latest / New Releases)
            LatestMovies = await _context.Movies
                .Include(m => m.GenreObj)
                .OrderByDescending(m => m.ReleaseDate)
                .Take(6)
                .ToListAsync(),

            // Danh sách thể loại
            Genres = await _context.Genres
                .OrderBy(g => g.Name)
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
