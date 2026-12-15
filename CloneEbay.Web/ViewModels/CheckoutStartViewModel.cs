namespace CloneEbay.Web.ViewModels;

public class CheckoutStartViewModel
{
    public int? ProductId { get; set; }
    public string PurchaseType { get; set; } = "FixedPrice";
    public int? OfferId { get; set; }
    public int Quantity { get; set; }
    public bool ShowChoice { get; set; }
    public bool IsGuest { get; set; }
    public bool EnableTestOrder { get; set; }
}
