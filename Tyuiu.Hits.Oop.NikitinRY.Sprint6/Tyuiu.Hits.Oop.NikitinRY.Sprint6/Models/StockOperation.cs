namespace Tyuiu.Hits.Oop.NikitinRY.Sprint6.Models
{
    public class StockOperation
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public OperationType Type { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Comment { get; set; } = "";
    }
}
