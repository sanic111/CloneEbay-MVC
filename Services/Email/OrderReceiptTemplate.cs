using System.Globalization;
using System.Net;
using System.Text;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;

namespace Services.Email;

public static class OrderReceiptTemplate
{
    public static string Subject(int orderId) => $"CloneEbay - Order received #{orderId}";
    private static string H(string? text) => WebUtility.HtmlEncode(text ?? "");
    private static string Money(decimal value) => "US $" + value.ToString("N2", CultureInfo.GetCultureInfo("en-US"));
    private static string PurchaseLabel(string type) => type switch
    {
        PurchaseRules.AuctionBuyItNow => "Auction - Buy It Now",
        PurchaseRules.AuctionWon => "Winning bid",
        PurchaseRules.BestOffer => "Accepted offer",
        _ => "Fixed price"
    };

    public static string Render(OrderEmailSnapshot order)
    {
        var rows = new StringBuilder();
        foreach (var item in order.Items)
        {
            rows.Append($@"<tr><td style=""padding:12px 8px;border-bottom:1px solid #ddd""><strong>{H(item.Title)}</strong><br/><span style=""color:#555;font-size:13px"">{H(PurchaseLabel(item.PurchaseType))} &middot; Qty {item.Quantity}</span></td><td style=""padding:12px 8px;text-align:right;border-bottom:1px solid #ddd"">{Money(item.UnitPrice)} each<br/><strong>{Money(item.UnitPrice * item.Quantity)}</strong></td></tr>");
        }
        var locality = string.Join(", ", new[] { order.City, order.State, order.PostalCode, order.Country }.Where(s => !string.IsNullOrWhiteSpace(s)));
        var address = string.Join("<br/>", new[] { order.Name, order.Street, order.Street2, locality }.Where(s => !string.IsNullOrWhiteSpace(s)).Select(H));
        var date = order.OrderDateUtc.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);
        return $@"<!doctype html><html lang=""en""><body style=""margin:0;background:#f4f4f4;font-family:Arial,sans-serif;color:#191919""><div style=""max-width:600px;margin:16px auto;background:#fff;padding:24px;line-height:1.5""><div style=""font-size:23px;font-weight:bold;color:#0968f2"">CloneEbay</div><h1 style=""font-size:25px;margin-bottom:8px"">Thanks for your order!</h1><p>Hi {H(order.Name)},</p><p>We've received your order. Payment was pending when this order was created. This is not a payment receipt.</p><p><strong>Order #{order.OrderId}</strong><br/>{date}</p><table style=""width:100%;border-collapse:collapse""><thead><tr><th style=""text-align:left;padding:8px;border-bottom:1px solid #ddd"">Item</th><th style=""text-align:right;padding:8px;border-bottom:1px solid #ddd"">Price</th></tr></thead><tbody>{rows}</tbody></table><h2 style=""font-size:18px"">Shipping address</h2><p>{address}</p><p style=""border-top:1px solid #ddd;padding-top:12px;font-size:19px""><strong>Order total: {Money(order.Total)}</strong></p><p style=""color:#555;font-size:13px"">Please keep this email for your records. Thank you for shopping with CloneEbay.</p></div></body></html>";
    }
}
