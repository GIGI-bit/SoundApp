namespace MusicService.API.Helpers
{

   
        public static class FileHelper
        {
            public static async Task<string> SaveFileAsync(IFormFile file, string rootPath, string folderName)
            {
                if (file == null || file.Length == 0)
                    return null;

                string folderPath = Path.Combine(rootPath, folderName);
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return $"{folderName}/{fileName}";
            }
        }
    

}
