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
            try
            {
                var response = await _httpClient.GetAsync($"/api/games");

                HandleErrorResponse(response);

                var result = await DeserializeResponseObject<List<GameDto>>(response);
                return result ?? new List<GameDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar jogos: {ex.Message}", ex);
            }
        }

        public async Task<GameDto> GetById(Guid id)
        {
            var response = await _httpClient.GetAsync($"/api/games/{id}");

            HandleErrorResponse(response);

            return await DeserializeResponseObject<GameDto>(response);
        }
    }
}