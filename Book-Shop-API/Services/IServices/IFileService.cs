namespace Book_Shop_API.Services.IServices
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file, string folderName);
        Task DeleteImageAsync(string imageUrl);
    }
}
