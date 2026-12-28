namespace EShopClaude.Catalog.Api;

public static class ProductSeed
{
    // The database generates the IDs in this order.
    public static Product[] Products =>
    [
        new() { Name = "Mechanical Keyboard", Description = "Compact, 75% layout", Price = 89.90m },
        new() { Name = "Wireless Mouse", Description = "Ergonomic, with silent clicks", Price = 39.50m },
        new() { Name = "27-inch Monitor", Description = "4K IPS panel with USB-C", Price = 279.00m },
        new() { Name = "USB-C Hub", Description = "Seven ports, including HDMI and Ethernet", Price = 45.00m },
        new() { Name = "Noise-Cancelling Headphones", Description = "Over-ear, 30-hour battery", Price = 199.99m },
        new() { Name = "HD Webcam", Description = "1080p with a privacy shutter", Price = 64.90m },
        new() { Name = "Laptop Stand", Description = "Adjustable aluminium stand", Price = 34.95m },
        new() { Name = "Desk Lamp", Description = "Dimmable LED with a warm light mode", Price = 49.00m },
    ];
}
