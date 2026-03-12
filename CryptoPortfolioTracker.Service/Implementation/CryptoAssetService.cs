using CryptoPortfolioTracker.Domain.Entities;
using CryptoPortfolioTracker.Domain.DTO;
using CryptoPortfolioTracker.Repository.Repository.Interfaces;
using CryptoPortfolioTracker.Service.Interface;

namespace CryptoPortfolioTracker.Service.Implementation;

public class CryptoAssetService : ICryptoAssetService
{
    private readonly ICryptoAssetRepository _cryptoAssetRepository;

    public CryptoAssetService(ICryptoAssetRepository cryptoAssetRepository)
    {
        _cryptoAssetRepository = cryptoAssetRepository;
    }

    public Task<IEnumerable<CryptoAsset>> FindAllAsync()
    {
        return _cryptoAssetRepository.GetAll();
    }

    public Task<CryptoAsset?> FindByIdAsync(Guid cryptoAssetId)
    {
        return _cryptoAssetRepository.GetByIdAsync(cryptoAssetId);
    }

    public async Task CreateAsync(CryptoAsset cryptoAsset)
    {
        await _cryptoAssetRepository.AddAsync(cryptoAsset);
    }

    public void Update(CryptoAsset cryptoAsset)
    {
        _cryptoAssetRepository.Update(cryptoAsset);
    }

    public void Delete(CryptoAsset cryptoAsset)
    {
        _cryptoAssetRepository.Delete(cryptoAsset);
    }

    public async Task UpdateFromApiAsync(IEnumerable<CoinMarketCryptoAssetDto> apiAssets)
    {
        foreach (var apiAsset in apiAssets)
        {
            var existingAsset = await _cryptoAssetRepository.GetBySymbolAsync(apiAsset.Symbol);

            if (existingAsset == null)
            {
                var newAsset = new CryptoAsset
                {
                    Id = Guid.NewGuid(),
                    Symbol = apiAsset.Symbol,
                    Name = apiAsset.Name,
                    IconURL = apiAsset.Symbol.ToLower(),
                    CurrentPrice = apiAsset.Quote.USD.Price
                };
                await _cryptoAssetRepository.AddAsync(newAsset);
            }
            else
            {
                existingAsset.CurrentPrice = apiAsset.Quote.USD.Price;
                await _cryptoAssetRepository.Update(existingAsset);
            }
        }
    }
}