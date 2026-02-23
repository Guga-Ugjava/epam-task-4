using ShopReports.Models;
using ShopReports.Reports;

namespace ShopReports.Services;

public class CustomerReportService : IDisposable
{
    private readonly ShopContext shopContext;
    private bool disposed = false;

    public CustomerReportService(ShopContext shopContext)
    {
        this.shopContext = shopContext;
    }

    public CustomerSalesRevenueReport GetCustomerSalesRevenueReport()
    {
        var lines = this.shopContext.Orders
            .Where(o => o.CustomerId.HasValue)
            .SelectMany(o => o.Details, (o, od) => new { o.Customer, od.PriceWithDiscount })
            .Where(x => x.Customer != null && x.Customer.Person != null)
            .GroupBy(x => new { x.Customer!.Id, x.Customer.Person!.FirstName, x.Customer.Person.LastName })
            .Select(g => new CustomerSalesRevenueReportLine
            {
                CustomerId = g.Key.Id,
                PersonFirstName = g.Key.FirstName ?? string.Empty,
                PersonLastName = g.Key.LastName ?? string.Empty,
                SalesRevenue = g.Sum(x => x.PriceWithDiscount),
            })
            .OrderByDescending(l => l.SalesRevenue)
            .ToList();

        return new CustomerSalesRevenueReport(lines, DateTime.Now);
    }

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                this.shopContext?.Dispose();
            }

            this.disposed = true;
        }
    }
}
