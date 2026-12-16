using Tyuiu.Hits.Oop.NikitinRY.Sprint6.Models;

namespace Tyuiu.Hits.Oop.NikitinRY.Sprint6.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly List<Product> _products = new();
        private readonly List<Employee> _employees = new();
        private readonly List<StockOperation> _operations = new();
        private readonly List<InventoryCheck> _checks = new();

        private int _productId = 1;
        private int _employeeId = 1;
        private int _operationId = 1;
        private int _checkId = 1;

        public List<Product> Products => _products;
        public List<Employee> Employees => _employees;
        public List<StockOperation> Operations => _operations;
        public List<InventoryCheck> InventoryChecks => _checks;

        public InventoryService()
        {
            // Демо-данные, чтобы сразу было что смотреть
            Employees.Add(new Employee { Id = _employeeId++, FullName = "Иван Петров", Position = "Менеджер" });
            Employees.Add(new Employee { Id = _employeeId++, FullName = "Анна Сидорова", Position = "Кладовщик" });

            Products.Add(new Product { Id = _productId++, Name = "Ноутбук", Sku = "NB-001", Price = 55000m, Quantity = 10, Category = "Электроника", MinStock = 3 });
            Products.Add(new Product { Id = _productId++, Name = "Мышь", Sku = "MS-001", Price = 1200m, Quantity = 4, Category = "Аксессуары", MinStock = 5 });
            Products.Add(new Product { Id = _productId++, Name = "Клавиатура", Sku = "KB-001", Price = 3500m, Quantity = 8, Category = "Аксессуары", MinStock = 4 });
        }

        public void AddProduct(Product product)
        {
            product.Id = _productId++;
            _products.Add(product);
        }

        public void RemoveProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                _products.Remove(product);
        }

        public void AddEmployee(Employee employee)
        {
            employee.Id = _employeeId++;
            _employees.Add(employee);
        }

        public void RemoveEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
                _employees.Remove(employee);
        }
        public bool AddOperation(StockOperation operation)
        {
            var product = _products.FirstOrDefault(p => p.Id == operation.ProductId);
            if (product == null)
                return false;

            if (operation.Quantity <= 0)
                return false;

            if (operation.Type == OperationType.Income)
            {
                product.Quantity += operation.Quantity;
            }
            else if (operation.Type == OperationType.Sale || operation.Type == OperationType.WriteOff)
            {
                if (product.Quantity < operation.Quantity)
                    return false;
                product.Quantity -= operation.Quantity;
            }

            operation.Id = _operationId++;
            operation.Date = DateTime.Now;
            _operations.Add(operation);
            return true;
        }

        public void AddInventoryCheck(InventoryCheck check)
        {
            check.Id = _checkId++;
            check.Date = DateTime.Now;

            // Применяем фактические остатки к товарам
            foreach (var item in check.Items)
            {
                var product = _products.FirstOrDefault(p => p.Id == item.ProductId);
                if (product != null)
                    product.Quantity = item.ActualQuantity;
            }

            _checks.Add(check);
        }

        public IEnumerable<Product> GetLowStock() =>
            _products.Where(p => p.Quantity <= p.MinStock);

        public IEnumerable<StockOperation> GetSales(DateTime? from = null, DateTime? to = null)
        {
            var query = _operations.Where(o => o.Type == OperationType.Sale);
            if (from.HasValue) query = query.Where(o => o.Date >= from.Value);
            if (to.HasValue) query = query.Where(o => o.Date <= to.Value);
            return query;
        }
    }
}
