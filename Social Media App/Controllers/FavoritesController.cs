using Microsoft.AspNetCore.Mvc;
using SocialMediaAppData.Services;

namespace Social_Media_App.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly IPostsService _postsService;
        public FavoritesController(IPostsService postsService)
        {
            _postsService = postsService;
        }
        public async  Task<IActionResult> Index()
        {
            int loggedInUser = 1;
            var myFavoritedPosts = await _postsService.GetAllFavoritedPostsAsync(loggedInUser);
            return View(myFavoritedPosts);
        }
    }
}
