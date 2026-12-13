namespace MVC_GymManagement.Services.Interfaces
{
    public interface IAttachmentService
    {
        // Saves the file under a new unique name and returns that name, or null if the file is rejected
        Task<string?> UploadAsync(Stream stream, string fileName, string folderName, CancellationToken ct = default);

        // Removes a stored file: true if removed, false if not
        bool Delete(string fileName, string folderName);

        // Reads a stored file back: its Stream + ContentType, or null
        (Stream Stream, string ContentType)? GetFile(string fileName, string folderName);
    }
}
