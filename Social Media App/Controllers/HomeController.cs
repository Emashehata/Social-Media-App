using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Social_Media_App.Data;
using Social_Media_App.Data.Models;
using Social_Media_App.ViewModels.Home;
using SocialMediaAppData.Helpers;
using SocialMediaAppData.Models;
using System.Diagnostics;

namespace Social_Media_App.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int loggedInUser = 1;
            var allPosts = await _context.Posts
                  .Where(n => (!n.IsPrivate || n.UserId == loggedInUser) && n.Reports.Count < 5 && !n.IsDeleted)
                  //.Where(n => !n.IsPrivate)
                  .Include(n => n.User)
                  .Include(n=>n.Likes)
                  .Include(n=>n.Favorites)
                  .Include(n=>n.Comments)
                  .ThenInclude(c=>c.User)
                  .Include(n => n.Reports)
                  .OrderByDescending(n => n.DateCreated)
                  .ToListAsync();
            return View(allPosts);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost(PostVM post)
        {
            //GET logged in user
            int loggedInUser = 1;
            //create a new Post
            var newPost = new Post
            {
                Content = post.Content,
                DateCreated = DateTime.UtcNow,
                DateUpdated = DateTime.UtcNow,
                ImageUrl = "",
                NrOfReports = 0,
                UserId = loggedInUser
            };
            //check and save the img
            if (post.Image != null && post.Image.Length > 0)
            {
                string rootFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                if (post.Image.ContentType.Contains("image"))
                {
                    string rootFolderPathImages = Path.Combine(rootFolderPath, "images/Uploaded");
                    Directory.CreateDirectory(rootFolderPathImages);
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(post.Image.FileName);
                    string filePath = Path.Combine(rootFolderPathImages, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await post.Image.CopyToAsync(stream);

                    //set the url to the new post object
                    newPost.ImageUrl = "/images/Uploaded/" + fileName;
                }
            }

            //save the post to the database
            await _context.Posts.AddAsync(newPost);
            await _context.SaveChangesAsync();

            //find and store hash tags
            var postHashtags = HashtagHelper.GetHashtags(post.Content);
            foreach (var hashtag in postHashtags)
            {
                var hashtagDb= await _context.Hashtags.FirstOrDefaultAsync(h => h.Name == hashtag);
                if(hashtagDb != null)
                {
                    hashtagDb.Count++;
                    hashtagDb.DateUpdated= DateTime.UtcNow;
                    _context.Hashtags.Update(hashtagDb);
                    await _context.SaveChangesAsync();

                }
                else
                {
                    var newHashtag = new Hashtag()
                    {
                        Name = hashtag,
                        Count = 1,
                        DateCreated = DateTime.UtcNow,
                        DateUpdated = DateTime.UtcNow
                    };
                    await _context.Hashtags.AddAsync(newHashtag);
                    await _context.SaveChangesAsync();
                }
                
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> TogglePostLike(PostLikeVM postLikeVM)
        {
            int loggedInUser = 1;
            var existingLike = await _context.Likes
                .FirstOrDefaultAsync(l => l.PostId == postLikeVM.PostId && l.UserId == loggedInUser);
            if (existingLike != null)
            {
                _context.Likes.Remove(existingLike);
                await _context.SaveChangesAsync();
            }
            else
            {
                var newLike = new Like()
                {
                    PostId = postLikeVM.PostId,
                    UserId = loggedInUser
                };
                await _context.Likes.AddAsync(newLike);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
            

        }
        [HttpPost]
        public async Task<IActionResult> AddPostComment(PostCommentVM postCommentVM)
        {
            int loggedInUser = 1;
            
                var newComment = new Comment()
                {
                    PostId = postCommentVM.PostId,
                    UserId = loggedInUser,
                    Content= postCommentVM.Content,
                    DateCreated= DateTime.UtcNow,
                    DateUpdated= DateTime.UtcNow
                };
                await _context.Comments.AddAsync(newComment);
                await _context.SaveChangesAsync();
            

            return RedirectToAction("Index");


        }

        [HttpPost]
        public async Task<IActionResult> AddPostReport(PostReportVM postReportVM)
        {
            int loggedInUserId = 1;

            //Creat a post object
            var newReport = new Report()
            {
                UserId = loggedInUserId,
                PostId = postReportVM.PostId,
                DateCreated = DateTime.UtcNow,
            };
            await _context.Reports.AddAsync(newReport);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> RemovePostComment(RemoveCommentVM removeCommentVM)
        {
            var commentDb = await _context.Comments.FirstOrDefaultAsync(c => c.Id == removeCommentVM.CommentId);

            if (commentDb != null)
            {
                _context.Comments.Remove(commentDb);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> TogglePostFavorite(PostFavoriteVM postFavoriteVM)
        {
            int loggedInUser = 1;
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(l => l.PostId == postFavoriteVM.PostId && l.UserId == loggedInUser);
            if (existingFavorite != null)
            {
                _context.Favorites.Remove(existingFavorite);
                await _context.SaveChangesAsync();
            }
            else
            {
                var newFavorite = new Favorite()
                {
                    PostId = postFavoriteVM.PostId,
                    UserId = loggedInUser
                };
                await _context.Favorites.AddAsync(newFavorite);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");


        }
        [HttpPost]
        public async Task<IActionResult> TogglePostVisibility(PostVisibilityVM postVisibilityVM)
        { 
            int loggedInUser = 1;
            var existingPost = await _context.Posts
                .FirstOrDefaultAsync(l => l.Id == postVisibilityVM.PostId && l.UserId== loggedInUser);
            if (existingPost != null)
            {
                existingPost.IsPrivate= !existingPost.IsPrivate;
                _context.Posts.Update(existingPost);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PostRemove(PostRemoveVM postRemoveVM)
        {
            var postDb = await _context.Posts.FirstOrDefaultAsync(c => c.Id == postRemoveVM.PostId);

            if (postDb != null)
            {
                postDb.IsDeleted = true;
                _context.Posts.Update(postDb);
                await _context.SaveChangesAsync();
                //update hashtags count
                var postHashtags = HashtagHelper.GetHashtags(postDb.Content);
                foreach (var hashtag in postHashtags)
                {
                    var hashtagDb = await _context.Hashtags.FirstOrDefaultAsync(h => h.Name == hashtag);
                    if (hashtagDb != null)
                    {
                        hashtagDb.Count--;
                        hashtagDb.DateUpdated = DateTime.UtcNow;
                        _context.Hashtags.Update(hashtagDb);
                        await _context.SaveChangesAsync();
                    }


                }
            }


            return RedirectToAction("Index");
        }
    }
}
