using ShopReports.Models;
using ShopReports.Reports;

namespace ShopReports.Services;

public class ProductReportService : IDisposable
{
    private readonly ShopContext shopContext;
    private bool disposed = false;

    public ProductReportService(ShopContext shopContext)
    {
        this.shopContext = shopContext;
    }

    public ProductCategoryReport GetProductCategoryReport()
    {
        var lines = this.shopContext.Categories
            .OrderBy(c => c.Name)
            .Select(c => new ProductCategoryReportLine
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
            })
            .ToList();

        return new ProductCategoryReport(lines, DateTime.Now);
    }

    public ProductReport GetProductReport()
    {
        var lines = this.shopContext.Products
            .OrderByDescending(p => p.Title.Title)
            .Select(p => new ProductReportLine
            {
                ProductId = p.Id,
                ProductTitle = p.Title.Title,
                Manufacturer = p.Manufacturer.Name,
                Price = p.UnitPrice,
            })
            .ToList();

        return new ProductReport(lines, DateTime.Now);
    }

    public FullProductReport GetFullProductReport()
    {
        var lines = this.shopContext.Products
            .OrderBy(p => p.Title.Title)
            .Select(p => new FullProductReportLine
            {
                ProductId = p.Id,
                Name = p.Title.Title,
                CategoryId = p.Title.CategoryId,
                Category = p.Title.Category.Name,
                Manufacturer = p.Manufacturer.Name,
                Price = p.UnitPrice,
            })
            .ToList();

        return new FullProductReport(lines, DateTime.Now);
    }

    public ProductTitleSalesRevenueReport GetProductTitleSalesRevenueReport()
    {
        var lines = this.shopContext.OrderDetails
            .GroupBy(od => od.Product.Title.Title)
            .Select(g => new ProductTitleSalesRevenueReportLine
            {
                ProductTitleName = g.Key,
                SalesRevenue = g.Sum(od => od.PriceWithDiscount),
                SalesAmount = g.Sum(od => od.ProductAmount),
            })
            .OrderByDescending(l => l.SalesRevenue)
            .ToList();

        return new ProductTitleSalesRevenueReport(lines, DateTime.Now);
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
