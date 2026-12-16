using Tyuiu.Hits.Oop.NikitinRY.Sprint6.Models;

namespace Tyuiu.Hits.Oop.NikitinRY.Sprint6.Services
{
    public interface IInventoryService
    {
        List<Product> Products { get; }
        List<Employee> Employees { get; }
        List<StockOperation> Operations { get; }
        List<InventoryCheck> InventoryChecks { get; }

        void AddProduct(Product product);
        void RemoveProduct(int id);
        void AddEmployee(Employee employee);
        void RemoveEmployee(int id);
        bool AddOperation(StockOperation operation);
        void AddInventoryCheck(InventoryCheck check);

        IEnumerable<Product> GetLowStock();
        IEnumerable<StockOperation> GetSales(DateTime? from = null, DateTime? to = null);
    }
}
