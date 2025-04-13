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

}