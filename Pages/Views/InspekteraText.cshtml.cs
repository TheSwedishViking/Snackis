using Microsoft.AspNetCore.Mvc.RazorPages;
using Snackis.Data;
using Snackis.Models;

namespace Snackis.Pages.Views
{
    public class InspekteraTextModel : PageModel
    {
        public Models.TextData Post { get; set; }
        public List<TextData> RelatedPosts { get; set; } = new();
        public int CurrentPostId { get; set; }
        public Category ThisCategory { get; set; } = new();


        public async Task OnGetAsync(int id)
        {
            CurrentPostId = id;


            var posts = await DataLoad.GetAllPostsAsync();
            Post = posts.FirstOrDefault(p => p.Id == id);

            var allCategories = await DataLoad.GetCategoriesAsync();
            ThisCategory = allCategories.FirstOrDefault(p => p.Id == Post.CategoryId);

            if (Post != null)
            {
                RelatedPosts = posts
                    .Where(p => p.UserId == Post.UserId && p.Id != id)
                    .ToList();
            }
        }
    }
}

