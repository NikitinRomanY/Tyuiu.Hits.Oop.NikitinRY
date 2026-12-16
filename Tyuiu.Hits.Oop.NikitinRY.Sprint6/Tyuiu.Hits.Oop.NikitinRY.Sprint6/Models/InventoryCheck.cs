namespace Tyuiu.Hits.Oop.NikitinRY.Sprint6.Models
{
    public class InventoryCheck
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string Comment { get; set; } = "";
        public List<InventoryItem> Items { get; set; } = new();
    }

    public class InventoryItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int RecordedQuantity { get; set; }
        public int ActualQuantity { get; set; }
        public int Difference => ActualQuantity - RecordedQuantity;
    }
}
