using Microsoft.AspNetCore.Http;
using CloudinaryDotNet.Actions;

namespace Lamasat.Application.Interfaces.IService {
    public interface IPhotoService {
        Task<ImageUploadResult> AddPhotoAsync(IFormFile file);
        Task<DeletionResult> DeletePhotoAsync(string publicId);
    }
}