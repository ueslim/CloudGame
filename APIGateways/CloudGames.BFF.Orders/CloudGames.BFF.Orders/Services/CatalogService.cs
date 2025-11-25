using CloudGames.BFF.Orders.DTOs;
using CloudGames.BFF.Orders.Settings;
using Microsoft.Extensions.Options;

namespace CloudGames.BFF.Orders.Services
{
    public interface ICatalogService
    {
        Task<List<GameDto>> GetAll();

        Task<GameDto> GetById(Guid id);
    }

    public class CatalogService : Service, ICatalogService
    {
        private readonly HttpClient _httpClient;

        public CatalogService(HttpClient httpClient, IOptions<AppServicesSettings> settings)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(settings.Value.CatalogUrl);
        }

        public async Task<List<GameDto>> GetAll()
        {
            var response = await _httpClient.GetAsync($"/api/games");

            HandleErrorResponse(response);

            return await DeserializeResponseObject<List<GameDto>>(response);
        }

        public async Task<GameDto> GetById(Guid id)
        {
            var response = await _httpClient.GetAsync($"/api/games/{id}");

            HandleErrorResponse(response);

            return await DeserializeResponseObject<GameDto>(response);
        }
    }
}