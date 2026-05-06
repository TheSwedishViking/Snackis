using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Data;
using Snackis.Models;

namespace Snackis.Pages.Views
{
    public class IndexModel : PageModel
    {

        public List<Category>? Categories { get; set; }
        public List<Models.TextData> Posts { get; set; }


        public int CurrentPage { get; set; } = 1;
        private const int PageSize = 3;




        public async Task OnGetAsync(int p = 1)
        {
            Categories = await DataLoad.GetCategoriesAsync();
            var allPosts = await DataLoad.GetAllPostsAsync();


            CurrentPage = p;

            Posts = allPosts
                .OrderByDescending(p => p.Id)   // newest first
                .Skip((p - 1) * PageSize)   // skip previous pages
                .Take(PageSize)                // take 3
                .ToList();
        }
    }
}



