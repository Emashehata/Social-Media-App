using SocialMediaAppData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaAppData.Services
{
    public interface IStoriesService
    {
        Task<List<Story>> GetAllStoriesAsync();
        Task<Story> CreateStoryAsync(Story story);
    }
}
