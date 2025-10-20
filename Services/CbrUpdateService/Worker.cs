using CbrUpdateService.Services;
using Repository;

namespace CbrUpdateService;

public class Worker(CbrCurrencyService currencyService, 
    RepositoryDbContext dbContext) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var currencies = await currencyService.GetCurrenciesAsDbModelAsync(cancellationToken);
            bool needSave = false;
            foreach (var currency in currencies)
            {
                var existingCurrency = dbContext.Currencies.FirstOrDefault(c => c.Name == currency.Name);
                if (existingCurrency != null)
                {
                    if (existingCurrency.Rate != currency.Rate)
                    {
                        existingCurrency.Rate = currency.Rate;
                        needSave = true;
                    }
                }
                else
                {
                    dbContext.Currencies.Add(new() { Name = currency.Name, Rate = currency.Rate });
                    needSave = true;
                }
            }

            if (needSave)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            await Task.Delay(60000, cancellationToken);
        }
    }
}
