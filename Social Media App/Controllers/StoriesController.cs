using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Social_Media_App.Data;
using Social_Media_App.ViewModels.Stories;
using SocialMediaAppData.Helpers.Enums;
using SocialMediaAppData.Models;
using SocialMediaAppData.Services;

namespace Social_Media_App.Controllers
{
    public class StoriesController : Controller
    {
        private readonly IStoriesService _storiesService;
        private readonly IFilesService _filesService;
        public StoriesController(IStoriesService storiesService, IFilesService filesService)
        {
            _storiesService = storiesService;
            _filesService = filesService;
        }

       
        [HttpPost]
        public async Task<IActionResult> CreateStory(StoryVM storyVM)
        {
            int loggedInUserId = 1;
            var imgUploadPath=await _filesService.UploadImageAsync(storyVM.Image, ImageFileType.StoryImage);

            var newStory = new Story
            {
                DateCreated = DateTime.UtcNow,
                IsDeleted = false,
                ImageUrl = imgUploadPath,
                UserId = loggedInUserId
            };

            //Check and save the image
            await _storiesService.CreateStoryAsync(newStory);
            return RedirectToAction("Index","Home");
        }
    }
}
