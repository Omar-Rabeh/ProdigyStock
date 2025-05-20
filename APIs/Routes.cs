namespace APIs;

public static class Routes
{
    public static class CompaniesRoutes
    {
        public const string BaseUrl = "/Company";
        public const string Delete = BaseUrl + "/{CompanyId}";
        public const string ReadById = BaseUrl + "/{CompanyId}";
        public const string Update = BaseUrl + "/{CompanyId}";

    }
    public static class CategoriesRoutes
    {
        public const string BaseUrl = "/Category";
        public const string Delete = BaseUrl + "/{CategoryId}";
        public const string ReadById = BaseUrl + "/{CategoryId}";
        public const string Update = BaseUrl + "/{CategoryId}";

    }
    
    public static class MasterProductRoutes
    {
        public const string BaseUrl = "/MasterProduct";
        public const string Delete = BaseUrl + "/{MasterProductId}";
        public const string ReadById = BaseUrl + "/{MasterProductId}";
        public const string Update = BaseUrl + "/{MasterProductId}";

        // category
        public const string ReadByCategoryId = CategoriesRoutes.ReadById + BaseUrl;
        public const string ReadSingleByCategoryId = CategoriesRoutes.ReadById + ReadById;
        public const string UpdateProductCategoryId = CategoriesRoutes.BaseUrl + ReadById;
    }
    
    public static class VariantTypeRoutes
    {
        public const string BaseUrl = "/VariantType";
        public const string Delete = BaseUrl + "/{VariantTypeId}";
        public const string ReadById = BaseUrl + "/{VariantTypeId}";
        public const string Update = BaseUrl + "/{VariantTypeId}";

    }
    
    public static class ProductRoutes
    {
        public const string BaseUrl = "/Product";
        public const string Delete = BaseUrl + "/{ProductId}";
        public const string ReadById = BaseUrl + "/{ProductId}";
        public const string Update = BaseUrl + "/{ProductId}";

        public const string ReadByMasterProductId = MasterProductRoutes.ReadById + BaseUrl;
        public const string ReadProductByMasterProductId = MasterProductRoutes.ReadById + ReadById;
        public const string UpdateProductMasterProductId = MasterProductRoutes.BaseUrl + ReadById;
    }
    
    public static class VariantDimensionRoutes
    {
        public const string BaseUrl  = "/VariantDimension";
        public const string Delete   = BaseUrl + "/{ProductId}/{VariantTypeId}";
        public const string ReadById = BaseUrl + "/{ProductId}/{VariantTypeId}";
        public const string Update   = BaseUrl + "/{ProductId}/{VariantTypeId}";
    }
    
    public static class WarehouseRoutes
    {
        public const string BaseUrl  = "/Warehouse";
        public const string Delete   = BaseUrl + "/{WarehouseId}";
        public const string ReadById = BaseUrl + "/{WarehouseId}";
        public const string Update   = BaseUrl + "/{WarehouseId}";
    }
    
    public static class InventoryRoutes
    {
        public const string BaseUrl  = "/Inventory";
        public const string Delete   = BaseUrl + "/{InventoryId}";
        public const string ReadById = BaseUrl + "/{InventoryId}";
        public const string Update   = BaseUrl + "/{InventoryId}";
    }
    
    public static class OrderRoutes
    {
        public const string BaseUrl  = "/Order";
        public const string Delete   = BaseUrl + "/{OrderId}";
        public const string ReadById = BaseUrl + "/{OrderId}";
        public const string Update   = BaseUrl + "/{OrderId}";
    }
    public static class OrderDetailRoutes
    {
        public const string BaseUrl  = "/OrderDetail";
        public const string Delete   = BaseUrl + "/{OrderDetailId}";
        public const string ReadById = BaseUrl + "/{OrderDetailId}";
        public const string Update   = BaseUrl + "/{OrderDetailId}";
    }
    public static class TransactionRoutes
    {
        public const string BaseUrl  = "/Transaction";
        public const string Delete   = BaseUrl + "/{TransactionId}";
        public const string ReadById = BaseUrl + "/{TransactionId}";
        public const string Update   = BaseUrl + "/{TransactionId}";
    }
}