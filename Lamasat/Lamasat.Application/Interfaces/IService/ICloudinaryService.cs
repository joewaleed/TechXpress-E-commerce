using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Lamasat.Application.Interfaces.IService {
    public interface ICloudinaryService {
        Task<string> UploadLogoAsync(IFormFile file);
    }
}