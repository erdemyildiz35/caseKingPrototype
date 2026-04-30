namespace CaseKingDashv1
{
    public class Order
    {
        public string OrderID { get; set; } = "";
        public string Customer { get; set; } = "";
        public string Status { get; set; } = "";
        public int Items { get; set; }
        public string Warehouse { get; set; } = "";
        public string TrackingNumber { get; set; } = "";
    }
}