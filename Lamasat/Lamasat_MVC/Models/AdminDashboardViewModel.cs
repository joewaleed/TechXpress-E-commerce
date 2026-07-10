using System.Collections.Generic;
using Lamasat.Application.DTOs.Category;
using Lamasat.Application.DTOs.User;

namespace Lamasat_MVC.Models {
    public class AdminDashboardViewModel {
        public IEnumerable<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public IEnumerable<UserDto> AllUsers { get; set; } = new List<UserDto>();
    }
}