using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;

namespace VeterinaryApp.Data.Helpers
{
    public class FileUploadHelper
    {
        private readonly string _webRootPath;
        // Папка, куда будем сохранять фото врачей
        private const string DoctorsPhotosRelativePath = "images/doctors";

        public FileUploadHelper(IWebHostEnvironment env)
        {
            _webRootPath = env.WebRootPath; 
        }

        // Сохраняет файл на диск и возвращает относительный путь для отображения
        public async Task<string> SaveFileAsync(IBrowserFile file)
        {
            // Полный путь к папке
            var fullFolder = Path.Combine(_webRootPath, DoctorsPhotosRelativePath);

            // Создаём папку, если её нет
            Directory.CreateDirectory(fullFolder);

            // Генерируем уникальное имя файла (GUID + расширение)
            var extension = Path.GetExtension(file.Name);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(fullFolder, uniqueFileName);

            // Читаем файл и сохраняем
            using (var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024))
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await stream.CopyToAsync(fileStream);
            }

            // Возвращаем относительный путь для отображения в <img src="...">
            return $"/images/doctors/{uniqueFileName}";
        }

        // Удаляет файл с диска
        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            // Превращаем "/images/doctors/file.jpg" в "wwwroot/images/doctors/file.jpg"
            var fullPath = Path.Combine(_webRootPath, relativePath.TrimStart('/'));

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
