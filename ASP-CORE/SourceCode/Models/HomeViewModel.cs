using System.Collections.Generic;

namespace _31241026283_NguyenThiHoaiThuong.Models
{
    public class HomeViewModel
    {
        public List<Movie> FeaturedMovies { get; set; } = new List<Movie>();
        public List<Movie> LatestMovies { get; set; } = new List<Movie>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
    }
}
