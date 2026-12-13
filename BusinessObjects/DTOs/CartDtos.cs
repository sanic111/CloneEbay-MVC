namespace BusinessObjects.DTOs;

public class CartInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string Title { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int? SellerId { get; set; }
    public string SellerName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Stock { get; set; }
    public bool Available { get; set; }
    public string Message { get; set; } = "";
    public decimal LineTotal => UnitPrice * Quantity;
}
