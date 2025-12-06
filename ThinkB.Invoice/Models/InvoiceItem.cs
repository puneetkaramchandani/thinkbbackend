namespace ThinkB.Invoice.Models
{
    public class InvoiceItem
    {
        public int ItemID { get; set; }
        public int InvoiceID { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }

        public Invoice Invoice { get; set; }
    }

}
