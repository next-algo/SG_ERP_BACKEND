namespace ERP.Common
{
    public class ShopifyVariantResponse
    {
        public VariantData data { get; set; }
    }

    public class VariantData
    {
        public ProductVariants productVariants { get; set; }
    }

    public class ProductVariants
    {
        public List<Edge> edges { get; set; }
    }

    public class Edge
    {
        public Node node { get; set; }
    }

    public class Node
    {
        public string id { get; set; }
        public InventoryItem inventoryItem { get; set; }
        public Product product { get; set; }
    }

    public class InventoryItem
    {
        public string id { get; set; }
        public InventoryLevels inventoryLevels { get; set; }
    }

    public class InventoryLevels
    {
        public List<InventoryEdge> edges { get; set; }
    }

    public class InventoryEdge
    {
        public InventoryNode node { get; set; }
    }

    public class InventoryNode
    {
        public Location location { get; set; }
    }

    public class Location
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class Product
    {
        public string id { get; set; }
    }


    public class ShopifyPriceUpdateResponse
    {
        public PriceUpdateData data { get; set; }
    }

    public class PriceUpdateData
    {
        public ProductVariantsBulkUpdate productVariantsBulkUpdate { get; set; }
    }

    public class ProductVariantsBulkUpdate
    {
        public List<ProductVariant> productVariants { get; set; }
        public List<UserError> userErrors { get; set; }
    }

    public class ProductVariant
    {
        public string id { get; set; }
        public string sku { get; set; }
        public string price { get; set; }
        public string compareAtPrice { get; set; }
    }

    public class UserError
    {
        public List<string> field { get; set; }
        public string message { get; set; }
    }


    public class ShopifyProductIds
    {
        public string? StoreName { get; set; }
        public string? ProductId { get; set; }
        public string? VariantId { get; set; }
        public string? InventoryId { get; set; }
        public string? LocationId { get; set; }
    }

    public class ShopifyStoreDetail
    {
        public string? storeName { get; set; }
        public string? storeAccessToken { get; set; }
        public string? storeIntegrationStatus { get; set; }

        //Dev Dashboard app credentials, used to generate a short lived access token
        public string? storeClientId { get; set; }
        public string? storeClientSecret { get; set; }
    }

    public class ShopifyTokenResponse
    {
        public string? access_token { get; set; }
        public string? scope { get; set; }
        public int expires_in { get; set; }
    }

    public class ShopifyInventoryState
    {
        public string? VariantId { get; set; }
        public string? InventoryItemId { get; set; }
        public bool Tracked { get; set; }
    }

    public class ShopifyTrackedUpdateResponse
    {
        public TrackedUpdateData? data { get; set; }
    }

    public class TrackedUpdateData
    {
        public InventoryItemUpdate? inventoryItemUpdate { get; set; }
    }

    public class InventoryItemUpdate
    {
        public TrackedInventoryItem? inventoryItem { get; set; }
        public List<UserError>? userErrors { get; set; }
    }

    public class TrackedInventoryItem
    {
        public string? id { get; set; }
        public bool tracked { get; set; }
    }

    public class ShopifyNodesResponse
    {
        public NodesData? data { get; set; }
    }

    public class NodesData
    {
        public List<ShopifyVariantNode?>? nodes { get; set; }
    }

    public class ShopifyVariantNode
    {
        public string? id { get; set; }
        public TrackedInventoryItem? inventoryItem { get; set; }
    }



}
