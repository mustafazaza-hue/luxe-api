namespace Luxe.Api.Services
{
    public interface IImageService
    {
        Task<string> SaveProductImageAsync(IFormFile file, int productId);
        Task<List<string>> SaveMultipleProductImagesAsync(List<IFormFile> files, int productId);
        Task<bool> DeleteImageAsync(string imageUrl);
        string GetImagePath(string relativeUrl);
        string GetImageUrl(string fileName, string folder = "products");
        List<string> GetAllowedExtensions();
        long GetMaxFileSize();
    }

    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ImageService> _logger;

        public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SaveProductImageAsync(IFormFile file, int productId)
        {
            try
            {
                // التحقق من الملف
                ValidateImageFile(file);

                // إنشاء اسم فريد
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueFileName = $"{Guid.NewGuid():N}{extension}";
                
                // المسار التلقائي
                var folderPath = Path.Combine(_environment.WebRootPath, "images", "products");
                var filePath = Path.Combine(folderPath, uniqueFileName);

                // إنشاء المجلد إذا لم يكن موجوداً
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // حفظ الملف
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // الرابط النهائي (تلقائي)
                var imageUrl = $"/images/products/{uniqueFileName}";
                
                _logger.LogInformation($"Image saved: {imageUrl} for product {productId}");
                return imageUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving image for product {productId}");
                throw;
            }
        }

        public async Task<List<string>> SaveMultipleProductImagesAsync(List<IFormFile> files, int productId)
        {
            var savedUrls = new List<string>();
            
            foreach (var file in files)
            {
                try
                {
                    var url = await SaveProductImageAsync(file, productId);
                    savedUrls.Add(url);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error saving image {file.FileName}");
                    // استمرار مع بقية الملفات
                }
            }
            
            return savedUrls;
        }

        public Task<bool> DeleteImageAsync(string imageUrl)
        {
            try
            {
                var fullPath = GetImagePath(imageUrl);
                
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation($"Image deleted: {imageUrl}");
                    return Task.FromResult(true);
                }
                
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting image: {imageUrl}");
                return Task.FromResult(false);
            }
        }

        public string GetImagePath(string relativeUrl)
        {
            // تحويل /images/products/file.jpg إلى مسار كامل
            if (relativeUrl.StartsWith("/"))
                relativeUrl = relativeUrl.Substring(1);
                
            return Path.Combine(_environment.WebRootPath, relativeUrl);
        }

        public string GetImageUrl(string fileName, string folder = "products")
        {
            return $"/images/{folder}/{fileName}";
        }

        private void ValidateImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file uploaded");

            if (file.Length > GetMaxFileSize())
                throw new ArgumentException($"File size exceeds {GetMaxFileSize() / (1024 * 1024)}MB limit");

            var allowedExtensions = GetAllowedExtensions();
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException($"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}");
        }

        public List<string> GetAllowedExtensions()
        {
            return new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
        }

        public long GetMaxFileSize()
        {
            return 10 * 1024 * 1024; // 10MB
        }
    }
}