using Microsoft.AspNetCore.Http;
using SocialMediaAppData.Helpers.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaAppData.Services
{
    public interface IFilesService
    {
        Task<string> UploadImageAsync(IFormFile file, ImageFileType imageFileType);
    }
}
