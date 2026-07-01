using System.Threading;
using System.Threading.Tasks;

namespace HotelManagement.Application.Common.Interfaces;

// Giao diện để tầng Application tương tác với DbContext mà không phụ thuộc trực tiếp vào Entity Framework
public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
