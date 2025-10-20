using Repository.Models;
using System.Xml.Serialization;
using CbrUpdateService.Models;

namespace CbrUpdateService.Services;

public class CbrCurrencyService
{
    private readonly HttpClient _httpClient;
    private const string CbrUrl = "https://www.cbr.ru/scripts/XML_daily.asp";

    public CbrCurrencyService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<ValCurs> GetCurrenciesAsync(CancellationToken cancellationToken, DateTime? date = null)
    {
        var url = CbrUrl;
        if (date.HasValue)
        {
            url += $"?date_req={date.Value:dd/MM/yyyy}";
        }

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var xmlContent = await response.Content.ReadAsStringAsync(cancellationToken);

        return DeserializeXml<ValCurs>(xmlContent);
    }

    public async Task<List<Currency>> GetCurrenciesAsDbModelAsync(CancellationToken cancellationToken, DateTime? date = null)
    {
        var valCurs = await GetCurrenciesAsync(cancellationToken, date);

        return [.. valCurs.Valutes.Select(v => new Currency
        {
            Name = v.Name,
            Rate = v.VunitRate
        })];
    }

    private static T DeserializeXml<T>(string xmlContent)
    {
        var serializer = new XmlSerializer(typeof(T));

        using var reader = new StringReader(xmlContent);
        return (T)serializer.Deserialize(reader)!;
    }
}
