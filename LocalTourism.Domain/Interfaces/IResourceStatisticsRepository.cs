
namespace LocalTourism.Domain.Interfaces
{
    public interface IResourceStatisticsRepository
    {
        Task<ResourceStatisticsDTO> GetOverviewAsync(int year);

        Task<List<YearlyResourceDTO>> GetYearlyAsync(int fromYear, int toYear);
    }
}