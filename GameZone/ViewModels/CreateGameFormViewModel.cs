using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using GameZone.Attributes;
using GameZone.Settings;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameZone.ViewModels
{
    public class CreateGameFormViewModel: GameFormViewModel
    {
      
        [AllowedExtension(FileSettings.AllowedExtension)]
        [MaxFileSize(FileSettings.MaxFileSizeInBytes)]
        
        public IFormFile Cover { get; set; } = default!;


    }
}
