using MVC_GymManagement.Services.Interfaces;

namespace MVC_GymManagement.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> UploadAsync(Stream stream, string fileName, string folderName, CancellationToken ct = default)
        {
            // 1. Check the stream: not null, readable, and not empty
            if (stream is null || !stream.CanRead || stream.Length == 0)
            {
                _logger.LogWarning("Upload rejected: the file is missing, unreadable or empty.");
                return null;
            }

            // 2. Check the size
            if (stream.Length > MaxFileSize)
            {
                _logger.LogWarning("Upload rejected: the file is bigger than {MaxFileSize} bytes.", MaxFileSize);
                return null;
            }

            // 3. Check the extension
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Upload rejected: the extension '{Extension}' is not allowed.", extension);
                return null;
            }

            try
            {
                // 4. Locate the folder, and create it if it's missing
                var folderPath = GetFolderPath(folderName);
                Directory.CreateDirectory(folderPath);

                // 5. Make the name unique
                var newFileName = $"{Guid.NewGuid()}{extension}";

                // 6. Build the full file path
                var filePath = Path.Combine(folderPath, newFileName);

                // 7. Copy the file into a new FileStream on the disk
                using var fileStream = new FileStream(filePath, FileMode.Create);
                await stream.CopyToAsync(fileStream, ct);

                // 8. Return the new name so it can be stored in the database
                return newFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed while saving the file to the '{FolderName}' folder.", folderName);
                return null;
            }
        }

        public bool Delete(string fileName, string folderName)
        {
            // 1. Check the inputs
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return false;

            try
            {
                // 2. Clean the name  3. Build the full path
                var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                // 4. File exists? delete it
                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                // 5. Something failed?
                _logger.LogError(ex, "Delete failed for '{FileName}' in the '{FolderName}' folder.", fileName, folderName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            // 1. Check the inputs
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            try
            {
                // 2. Clean the name & build the path
                var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                // 3. File exists?
                if (!File.Exists(filePath))
                    return null;

                // 4. Pick the ContentType from the extension
                var contentType = Path.GetExtension(filePath).ToLowerInvariant() switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => "application/octet-stream"
                };

                // 5. Open a read stream: the caller (File(...)) closes it after sending
                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return (stream, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetFile failed for '{FileName}' in the '{FolderName}' folder.", fileName, folderName);
                return null;
            }
        }

        // One place for the folder path, so Upload, Delete and GetFile always agree
        // Files live in wwwroot/images/{folderName}
        private string GetFolderPath(string folderName)
            => Path.Combine(_environment.WebRootPath, "images", folderName);
    }
}
