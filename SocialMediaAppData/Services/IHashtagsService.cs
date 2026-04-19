using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaAppData.Services
{
    public interface IHashtagsService
    {
        Task ProcessHashtagsForNewPostAsync(string content);
        Task ProcessHashtagsForRemovedPostAsync(string content);
    }
}
