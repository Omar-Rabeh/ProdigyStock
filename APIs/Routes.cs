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

}