using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Data;
using Snackis.Models;

namespace Snackis.Pages.Views
{
    public class CategoryPageModel : PageModel
    {

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public List<TextData> Posts { get; set; } = new();
        public Category ThisCategory { get; set; } = new();

        public async Task OnGetAsync()
        {
            var allCategories = await DataLoad.GetCategoriesAsync();
            ThisCategory = allCategories.FirstOrDefault(p => p.Id == Id);

            var allPosts = await DataLoad.GetAllPostsAsync();
            Posts = allPosts.Where(p => p.CategoryId == Id).ToList();
        }
    }
}
