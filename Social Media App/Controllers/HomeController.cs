using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Social_Media_App.Data;
using Social_Media_App.Data.Models;
using Social_Media_App.ViewModels.Home;
using SocialMediaAppData.Helpers;
using SocialMediaAppData.Helpers.Enums;
using SocialMediaAppData.Models;
using SocialMediaAppData.Services;
using System.Diagnostics;

namespace Social_Media_App.Controllers
{
    public class HomeController : Controller
    {
       
        private readonly IPostsService _postsService;
        private readonly IHashtagsService _hashtagsService;
        private readonly IFilesService _filesService;

        public HomeController( IPostsService postsService , IHashtagsService hashtagsService, IFilesService filesService)
        { 
            _postsService = postsService;
            _hashtagsService = hashtagsService;
            _filesService = filesService;
        }

        public async Task<IActionResult> Index()
        {
            int loggedInUser = 1;
            var allPosts = await _postsService.GetAllPostsAsync(loggedInUser);
            return View(allPosts);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost(PostVM post)
        {
            //GET logged in user
            int loggedInUser = 1;
            var imgUploadResult = await _filesService.UploadImageAsync(post.Image,ImageFileType.PostImage );  
            //create a new Post
            var newPost = new Post
            {
                Content = post.Content,
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                ImageUrl = imgUploadResult,
                NrOfReports = 0,
                UserId = loggedInUser
            };
        

            //save the post to the database
            await _postsService.CreatePostAsync(newPost);
 
            //find and store hash tags
            await _hashtagsService.ProcessHashtagsForNewPostAsync(post.Content);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM)
        {
            int loggedInUser = 1;
            await _postsService.TogglePostLikeAsync(postLikeVM.PostId, loggedInUser);
            return RedirectToAction("Index");
            

        }
        [HttpPost]
        public async Task<IActionResult> AddPostComment(PostCommentVM postCommentVM)
        {
            int loggedInUser = 1;
            await _postsService.AddPostCommentAsync(new Comment
            {
                Content = postCommentVM.Content,
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                PostId = postCommentVM.PostId,
                UserId = loggedInUser
            });
            return RedirectToAction("Index");


        }

        [HttpPost]
        public async Task<IActionResult> AddPostReport(PostReportVM postReportVM)
        {
            int loggedInUserId = 1;
            await _postsService.ReportPostAsync(postReportVM.PostId, loggedInUserId);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> RemovePostComment(RemoveCommentVM removeCommentVM)
        {
            await _postsService.RemovePostCommentAsync(removeCommentVM.CommentId);

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> TogglePostFavorite(PostFavoriteVM postFavoriteVM)
        {
            int loggedInUser = 1;
            await _postsService.TogglePostFavoriteAsync(postFavoriteVM.PostId, loggedInUser);
            return RedirectToAction("Index");


        }
        [HttpPost]
        public async Task<IActionResult> TogglePostVisibility(PostVisibilityVM postVisibilityVM)
        { 
            int loggedInUser = 1;
            await _postsService.TogglePostVisibilityAsync(postVisibilityVM.PostId, loggedInUser);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PostRemove(PostRemoveVM postRemoveVM)
        {
            var postRemoved=await _postsService.RemovePostAsync(postRemoveVM.PostId);

            //update hashtags count
            await _hashtagsService.ProcessHashtagsForRemovedPostAsync(postRemoved.Content);
            return RedirectToAction("Index");
        }
    }
}
