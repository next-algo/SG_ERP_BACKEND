using AutoMapper;
using DinkToPdf;
using ERP.Common.ViewModel.ReceivableAgeing;
using Nustache.Core;
using System.ComponentModel;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ERP.Common.Helper
{
    public static class _Security
    {
        /// <summary>
        /// Used to check user send allowed branches or not
        /// </summary>
        /// <param name="BranchCode">Branch Code</param>
        /// <returns></returns>
        //public static string CheckBranchAuthorization(string BranchCode)
        //{
        //    var allowedBranches = Common.UserSession.AllowedBranchesCode;

        //    if (string.Equals(BranchCode, Common.Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
        //    {
        //        return string.Join(",", allowedBranches);
        //    }
        //    else
        //    {
        //        var toCheckBranchArray = BranchCode.Split(',');

        //        Check whether the user has access to all the branches in the salesFilter
        //        if (toCheckBranchArray.Any(x => !allowedBranches.Contains(x)))
        //        {
        //            return "";
        //        }

        //    }
        //    return BranchCode;
        //}

        public static UserSessionVM CheckJWTToken(this string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);

            return new UserSessionVM
            {
                UserId = jwtToken.Claims.First(claim => claim.Type == "nameid").Value,
                UserName = jwtToken.Claims.First(claim => claim.Type == "unique_name").Value,
                UserRole = jwtToken.Claims.First(claim => claim.Type == "role").Value,
                IsChangeLogAllow = jwtToken.Claims.First(claim => claim.Type == "role").Value == Roles.SuperAdmin ||
                                   jwtToken.Claims.First(claim => claim.Type == "role").Value == Roles.Admin ? true : false
            };
        }

        public static bool CheckUserSystemTime(string CurrentTime)
        {
            string format = "dd/MM/yyyy hh:mm:ss tt";
            CultureInfo provider = CultureInfo.InvariantCulture;

            var SystemTime = DateTime.ParseExact(CurrentTime, format, provider);
            var TimeShouldBe = DateTime.UtcNow.AddHours(_DateTime.GetUTCOffset());
            var TimeDifference = TimeShouldBe - SystemTime;

            if (TimeDifference.TotalMinutes > 15 || TimeDifference.TotalMinutes < -15)
            {
                throw new Exception($"Invalid Time of Your System ({SystemTime.ToString("dd/MM/yyyy hh:mm:ss tt")}). Your System Time Should be {TimeShouldBe.ToString("dd/MM/yyyy hh:mm:ss tt")}");
            }

            return true;
        }

        public static bool ContainsDebitOrCredit(this List<object> list)
        {
            foreach (object obj in list)
            {
                string? str = obj.ToString(); // Attempt to cast the object to a string
                if (str != null && (str.Contains("DebitAmount") || str.Contains("CreditAmount")))
                {
                    return true; // If the string contains "DebitAmount" or "CreditAmount", return true
                }
            }
            return false; // If none of the objects contain "DebitAmount" or "CreditAmount", return false
        }
    }
    public static class _DateTime
    {
        public static DateTime Now()
        {
            return DateTime.UtcNow.AddHours(TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours);
        }

        public static string GetMonthName(int month)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(month);
        }

        public static int GetUTCOffset()
        {
            TimeZoneInfo pakistanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            DateTime utcNow = DateTime.UtcNow;
            return pakistanTimeZone.GetUtcOffset(utcNow).Hours;
        }
        public static DateTime GetLastDateOfMonth(int month, int year)
        {
            return new DateTime(year, month, DateTime.DaysInMonth(year, month));
        }
    }

    public static class _Converter
    {
        public static string TypeConverter(string Type)
        {
            if (Type == Common.TransactionType.INV)
                return "SAL";
            return Type;
        }
        public static string ConvertNumberIntoCurrency(double? number)
        {
            return String.Format("{0:n0}", number);
        }
        public static string BoolArrayToString(bool[] priviligies)
        {
            return string.Join(",", priviligies.Select(b => b.ToString()).ToArray());
        }

        public static bool[] ConvertStringToBoolArray(string priviligies)
        {
            var _tempArray = priviligies.Split(",");
            bool[] _result = new bool[_tempArray.Length];

            for (int i = 0; i < _tempArray.Length; i++)
            {
                _result[i] = Convert.ToBoolean(_tempArray[i].ToLower());
            }
            return _result;
        }

        public static List<double> ConvertLedgerToAgeingIndex(List<AccountLedger> accountLedger, int daysGap)
        {
            List<double> result = new List<double> { 0, 0, 0, 0, 0, 0 };
            foreach (var item in accountLedger)
            {
                if (item.IsCollected)
                    continue;

                int index = (int)item.TotalDays / daysGap;

                if (index > 5) index = 5;

                result[index] += item.DebitAmount;
            }
            return result;
        }
        public static List<double> ConvertInstallerToAgeingIndex(List<InstallerAgeingReport> installations, int daysGap)
        {
            List<double> result = new()
           {
               0, 0, 0, 0, 0, 0
           };

            foreach (var item in installations)
            {
                int index = (int)item.TotalDays / daysGap;

                if (index > 5)
                    index = 5;

                result[index] += item.IsCompleted
                      ? item.Quantity ?? 0
                      : 0;
            }

            return result;
        }
        public static List<double> ConvertTechnicianToAgeingIndex(List<TechnicianAgeingReport> technician, int hoursGap)
        {
            if (hoursGap <= 0)
                throw new ArgumentException("Hours Gap must be greater than zero.");

            List<double> result = new()
           {
               0, 0, 0, 0, 0, 0
           };

            foreach (var item in technician)
            {
                int index = item.Hours <= hoursGap ? 0 : ((int)item.Hours - 1) / hoursGap;

                if (index > 5)
                    index = 5;

                result[index] += item.IsCompleted
                      ? item.Quantity ?? 0
                      : 0;
            }

            return result;
        }

        public static List<double> ConvertLedgerToPayableAgeingIndex(List<AccountLedger> accountLedger, int daysGap)
        {
            List<double> result = new List<double> { 0, 0, 0, 0, 0, 0 };
            foreach (var item in accountLedger)
            {
                if (item.IsCollected)
                    continue;

                int index = (int)item.TotalDays / daysGap;

                if (index > 5) index = 5;

                result[index] += item.CreditAmount;
            }
            return result;
        }

        public static string[] GenerateRanges(int gap, int rangeLength)
        {
            string[] ranges = new string[rangeLength];
            int start = 0;
            int end = 0;

            for (int i = 0; i < rangeLength - 1; i++)
            {
                if (start != 0)
                    end = start + gap - 1;
                else
                    end = start + gap;

                ranges[i] = $"{start}-{end}";
                start = end + 1;
            }

            ranges[rangeLength - 1] = $"{start}+";

            return ranges;
        }

        public static string FormatPhoneNumbers(string phoneNumbers)
        {
            if (string.IsNullOrWhiteSpace(phoneNumbers))
                return string.Empty;

            // Use regex to find the first valid 11-digit number starting with '0'
            Match match = Regex.Match(phoneNumbers, @"0\d{10}");
            if (match.Success)
            {
                // Format the found number to include '+92'
                return Regex.Replace(match.Value, @"^0(\d+)$", "+92$1");
            }

            // Return an empty string if no valid number is found
            return string.Empty;
        }

        public static string ProcessTemplate(string? template, Dictionary<string, string>? data)
        {
            return Render.StringToString(template, data);
        }
    }

    public static class _Extension
    {
        public static long GetSaleCount(this List<SaleVM> sale, string Code)
        {
            if (Code == Common.SaleCode.Credit)
                return sale.Where(x => x.Name != SaleCode.Cash && x.Name != SaleCode.Installment).Sum(x => x.Count);

            return sale.Where(x => x.Name == Code).Sum(x => x.Count);
        }
        public static long GetSRNCount(this List<SaleVM> sale, string Code)
        {
            // Count Represent SaleReturn Count

            if (Code == Common.SaleCode.Credit)
                return sale.Where(x => x.Name != SaleCode.Cash && x.Name != SaleCode.Installment).Sum(x => x.Count2);

            return sale.Where(x => x.Name == Code).Sum(x => x.Count2);
        }
        public static long GetSum(this List<SaleVM> sale, string Code)
        {
            if (Code == Common.SaleCode.Credit)
                return sale.Where(x => x.Name != SaleCode.Cash && x.Name != SaleCode.Installment).Sum(x => x.Total);

            return sale.Where(x => x.Name == Code).Sum(x => x.Total);
        }

        public static double? GetTotalMargin(this List<SaleVM> sale, string Code)
        {
            if (Code == Common.SaleCode.Credit)
                return sale.Where(x => x.Name != SaleCode.Cash && x.Name != SaleCode.Installment).Sum(x => x.Count3);

            return sale.Where(x => x.Name == Code).Sum(x => x.Count3);
        }

        #region SHOPIFY

        public static async Task<string?> UpdateShopifyStock(string storeName, string accessToken, string inventoryItemId, string locationId, int quantity)
        {
            var mutation = @"
                            mutation inventorySetQuantities($input: InventorySetQuantitiesInput!) {
                              inventorySetQuantities(input: $input) {
                                inventoryAdjustmentGroup {
                                  changes {
                                    name
                                    delta
                                  }
                                }
                                userErrors {
                                  field
                                  message
                                }
                              }
                            }";

            var requestBody = new
            {
                query = mutation,
                variables = new
                {
                    input = new
                    {
                        name = "available",
                        reason = "correction",
                        ignoreCompareQuantity = true,
                        quantities = new[]
                        {
                            new
                            {
                                inventoryItemId = inventoryItemId,
                                locationId = locationId,
                                quantity = quantity
                            }
                        }
                    }
                }
            };

            var response = await _shopifyClient.SendAsync(BuildShopifyRequest(storeName, accessToken, requestBody));
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return $"HTTP Error: {responseString}";

            return responseString;
        }

        /// <summary>
        /// Turns inventory tracking on or off for a variant.
        /// An untracked variant is always purchasable on the website whatever its quantity is,
        /// which is how an item is put In Stock without publishing the real quantity.
        /// </summary>
        public static async Task<bool> SetShopifyInventoryTracked(string StoreName, string AccessToken, string InventoryItemId, bool Tracked)
        {
            var mutation = @"
                            mutation inventoryItemUpdate($id: ID!, $input: InventoryItemInput!) {
                              inventoryItemUpdate(id: $id, input: $input) {
                                inventoryItem {
                                  id
                                  tracked
                                }
                                userErrors {
                                  field
                                  message
                                }
                              }
                            }";

            var requestBody = new
            {
                query = mutation,
                variables = new
                {
                    id = InventoryItemId,
                    input = new { tracked = Tracked }
                }
            };

            var response = await _shopifyClient.SendAsync(BuildShopifyRequest(StoreName, AccessToken, requestBody));
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return false;

            var result = JsonSerializer.Deserialize<ShopifyTrackedUpdateResponse>(responseString);

            if (result?.data?.inventoryItemUpdate?.userErrors?.Any() == true)
                return false;

            return result?.data?.inventoryItemUpdate?.inventoryItem?.tracked == Tracked;
        }

        /// <summary>
        /// Reads the current tracking state of many variants in one call so the job
        /// only writes to Shopify for the items whose availability actually changed.
        /// </summary>
        public static async Task<Dictionary<string, bool>> GetShopifyTrackedStates(string StoreName, string AccessToken, List<string> VariantIds)
        {
            var states = new Dictionary<string, bool>();

            if (VariantIds == null || !VariantIds.Any())
                return states;

            var query = @"
                        query variantTracking($ids: [ID!]!) {
                            nodes(ids: $ids) {
                                ... on ProductVariant {
                                    id
                                    inventoryItem {
                                        id
                                        tracked
                                    }
                                }
                            }
                        }";

            //Shopify caps the nodes lookup, so the ids are sent in batches
            foreach (var batch in VariantIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Chunk(200))
            {
                var requestBody = new
                {
                    query = query,
                    variables = new { ids = batch }
                };

                var response = await _shopifyClient.SendAsync(BuildShopifyRequest(StoreName, AccessToken, requestBody));

                if (!response.IsSuccessStatusCode)
                    continue;

                var responseString = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<ShopifyNodesResponse>(responseString);

                foreach (var node in result?.data?.nodes ?? new List<ShopifyVariantNode?>())
                {
                    if (node?.id == null || node.inventoryItem == null)
                        continue;

                    states[node.id] = node.inventoryItem.tracked;
                }
            }

            return states;
        }
        //public static async Task<ShopifyProductIds?> GetProductIdBySkuFromWebsite(string StoreName, string AccessToken, string sku)
        //{
        //    string shopifyUrl = $"https://{StoreName}.myshopify.com/admin/api/2026-01/graphql.json";
        //    string accessToken = AccessToken;

        //    using var client = new HttpClient();
        //    client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", accessToken);

        //    var query = @"
        //                query getVariantInventory($sku: String!) {
        //                  productVariants(first: 1, query: $sku) {
        //                    edges {
        //                      node {
        //                        id
        //                        sku
        //                        inventoryItem {
        //                          id
        //                        }
        //                        product {
        //                          id
        //                        }
        //                      }
        //                    }
        //                  }
        //                }";

        //    var requestBody = new
        //    {
        //        query = query,
        //        variables = new
        //        {
        //            sku = sku
        //        }
        //    };

        //    var json = System.Text.Json.JsonSerializer.Serialize(requestBody);

        //    var content = new StringContent(json, Encoding.UTF8, "application/json");

        //    var response = await client.PostAsync(shopifyUrl, content);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var responseString = await response.Content.ReadAsStringAsync();

        //        var result = JsonSerializer.Deserialize<ShopifyVariantResponse>(responseString);

        //        var variant = result?.data?.productVariants?.edges?.FirstOrDefault()?.node;

        //        if (variant != null)
        //        {
        //            string variantId = variant.id;
        //            string inventoryItemId = variant.inventoryItem?.id;
        //            string productId = variant.product?.id;

        //            return new ShopifyProductIds
        //            {
        //                ProductId = productId,
        //                VariantId = variantId,
        //                StoreName = StoreName,
        //                InventoryId = inventoryItemId,
        //            };
        //        }
        //    }
        //    return null;
        //}

        public const string SHOPIFY_API_VERSION = "2026-01";

        //One client for the whole app, a new HttpClient per call exhausts sockets
        private static readonly HttpClient _shopifyClient = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        //Tokens from the client credentials grant expire in 24 hours, keep them per store until shortly before that
        private static readonly Dictionary<string, (string Token, DateTime ExpiresAtUtc)> _shopifyTokenCache = new(StringComparer.OrdinalIgnoreCase);

        private static readonly SemaphoreSlim _shopifyTokenLock = new(1, 1);

        public static HttpRequestMessage BuildShopifyRequest(string StoreName, string AccessToken, object body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"https://{StoreName}.myshopify.com/admin/api/{SHOPIFY_API_VERSION}/graphql.json");
            request.Headers.Add("X-Shopify-Access-Token", AccessToken);
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            return request;
        }

        /// <summary>
        /// Exchanges the Dev Dashboard app credentials for an Admin API access token.
        /// Shopify only issues short lived tokens now, so the result is cached until it is about to expire.
        /// </summary>
        public static async Task<string?> GetShopifyAccessToken(string StoreName, string ClientId, string ClientSecret)
        {
            if (string.IsNullOrWhiteSpace(StoreName) || string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ClientSecret))
                return null;

            if (_shopifyTokenCache.TryGetValue(StoreName, out var cached) && cached.ExpiresAtUtc > DateTime.UtcNow)
                return cached.Token;

            await _shopifyTokenLock.WaitAsync();

            try
            {
                //Another caller may have refreshed it while this one was waiting
                if (_shopifyTokenCache.TryGetValue(StoreName, out cached) && cached.ExpiresAtUtc > DateTime.UtcNow)
                    return cached.Token;

                var body = new
                {
                    client_id = ClientId,
                    client_secret = ClientSecret,
                    grant_type = "client_credentials"
                };

                var request = new HttpRequestMessage(HttpMethod.Post, $"https://{StoreName}.myshopify.com/admin/oauth/access_token")
                {
                    Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
                };

                var response = await _shopifyClient.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return null;

                var result = JsonSerializer.Deserialize<ShopifyTokenResponse>(responseString);

                if (string.IsNullOrWhiteSpace(result?.access_token))
                    return null;

                //Refresh an hour early so a long running job never fails on an expiry
                var expiresAt = DateTime.UtcNow.AddSeconds(result.expires_in).AddHours(-1);

                _shopifyTokenCache[StoreName] = (result.access_token, expiresAt);

                return result.access_token;
            }
            finally
            {
                _shopifyTokenLock.Release();
            }
        }

        /// <summary>
        /// Reports exactly what Shopify answers when the app credentials are exchanged for a token.
        /// GetShopifyAccessToken hides every failure behind a null, which makes a misconfigured
        /// store and a blocked outbound connection look identical.
        /// </summary>
        public static async Task<string> TestShopifyConnection(string StoreName, string ClientId, string ClientSecret)
        {
            if (string.IsNullOrWhiteSpace(StoreName))
                return "FAIL: store name is empty";

            if (string.IsNullOrWhiteSpace(ClientId))
                return "FAIL: client id is empty (credentials did not load from the settings)";

            if (string.IsNullOrWhiteSpace(ClientSecret))
                return "FAIL: client secret is empty (credentials did not load from the settings)";

            try
            {
                var body = new
                {
                    client_id = ClientId,
                    client_secret = ClientSecret,
                    grant_type = "client_credentials"
                };

                var request = new HttpRequestMessage(HttpMethod.Post, $"https://{StoreName}.myshopify.com/admin/oauth/access_token")
                {
                    Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
                };

                var response = await _shopifyClient.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return $"FAIL: HTTP {(int)response.StatusCode} - {responseString}";

                var result = JsonSerializer.Deserialize<ShopifyTokenResponse>(responseString);

                if (string.IsNullOrWhiteSpace(result?.access_token))
                    return $"FAIL: no access_token in response - {responseString}";

                return $"OK: token received, expires in {result.expires_in}s, scopes: {result.scope}";
            }
            catch (Exception ex)
            {
                return $"FAIL: {ex.GetType().Name} - {ex.Message} - {ex.InnerException?.Message}";
            }
        }

        public static async Task<ShopifyProductIds?> GetProductIdBySkuFromWebsite(string StoreName, string AccessToken, string sku)
        {

            var query = @"
                        query getVariantInventory($sku: String!) {
                            productVariants(first: 1, query: $sku) {
                            edges {
                                node {
                                id
                                sku
                                title
                                price
                                compareAtPrice
                                inventoryQuantity

                                inventoryItem {
                                    id
                                    inventoryLevels(first: 1) {
                                    edges {
                                        node {
                                        location {
                                            id
                                        }
                                        }
                                    }
                                    }
                                }

                                product {
                                    id
                                    title
                                    descriptionHtml
                                    handle
                                }
                                }
                            }
                            }
                        }";

            var requestBody = new
            {
                query = query,
                variables = new
                {
                    sku = $"sku:{sku}"
                }
            };

            var response = await _shopifyClient.SendAsync(BuildShopifyRequest(StoreName, AccessToken, requestBody));
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return null;

            var result = JsonSerializer.Deserialize<ShopifyVariantResponse>(responseString);

            var variant = result?.data?.productVariants?.edges?.FirstOrDefault()?.node;

            if (variant == null)
                return null;

            var location = variant.inventoryItem?
                .inventoryLevels?
                .edges?
                .FirstOrDefault()?
                .node?
                .location;

            return new ShopifyProductIds
            {
                ProductId = variant.product?.id,
                VariantId = variant.id,
                InventoryId = variant.inventoryItem?.id,
                LocationId = location?.id,
                StoreName = StoreName
            };
        }

        public static async Task<bool> UpdateProductPriceOnShopifyWebsite(string StoreName, string AccessToken, ShopifyProductIds ProductIds, double WebRate, double WebDiscountRate)
        {
            string query = @"
                            mutation updateVariantPrice($productId: ID!, $variants: [ProductVariantsBulkInput!]!) {
                                productVariantsBulkUpdate(productId: $productId, variants: $variants) {
                                productVariants {
                                    id
                                    sku
                                    price
                                    compareAtPrice
                                }
                                userErrors {
                                    field
                                    message
                                    }
                                }
                            }";

            //Shopify parses these as decimals, the server culture must not decide the separator
            string price;

            //Null clears the strike through price, sending "0" leaves a Rs 0 compare at price on the website
            string? compareAtPrice = null;

            if (WebDiscountRate < WebRate && WebDiscountRate != 0)
            {
                compareAtPrice = WebRate.ToString(CultureInfo.InvariantCulture);
                price = WebDiscountRate.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                price = WebRate.ToString(CultureInfo.InvariantCulture);
            }

            var requestBody = new
            {
                query = query,
                variables = new
                {
                    productId = ProductIds.ProductId,
                    variants = new[]
                    {
                        new
                        {
                            id = ProductIds.VariantId,
                            price = price,
                            compareAtPrice = compareAtPrice
                        }
                    }
                }
            };

            var response = await _shopifyClient.SendAsync(BuildShopifyRequest(StoreName, AccessToken, requestBody));

            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return false;

            var result = JsonSerializer.Deserialize<ShopifyPriceUpdateResponse>(responseString);

            //Shopify answers 200 and reports the real failure inside userErrors
            if (result?.data?.productVariantsBulkUpdate?.userErrors?.Any() == true)
                return false;

            return result?.data?.productVariantsBulkUpdate?.productVariants?.FirstOrDefault() != null;
        }

        #endregion

    }

    public static class QueryParametersExtensions
    {

        public static double GetTotalPages(this QueryParameters queryParameters, int totalCount)
        {
            return Math.Ceiling(totalCount / (double)queryParameters.PageCount);
        }

        public static bool HasQuery(this QueryParameters queryParameters)
        {
            return queryParameters.Search != "null";
        }

        public static bool HasQuery(this InvoiceQueryParameters queryParameters)
        {
            return queryParameters.Search != "null";
        }

        public static string FindSortOrder(this QueryParameters queryParameters)
        {
            if (!String.IsNullOrEmpty(queryParameters.OrderBy))
            {
                return queryParameters.Order == 1 ? queryParameters.OrderBy + " asc" : queryParameters.OrderBy + "  desc";
            }
            return "";
        }
        public static string FindSortOrder(this InvoiceQueryParameters queryParameters)
        {
            if (!String.IsNullOrEmpty(queryParameters.OrderBy))
            {
                return queryParameters.Order == 1 ? queryParameters.OrderBy + " asc" : queryParameters.OrderBy + "  desc";
            }
            return "";
        }

        public static string FindMonths(this string queryParameters)
        {
            string monthsValue = "";

            int monthsIndex = queryParameters.IndexOf("Months: ");

            if (monthsIndex != -1)
            {
                monthsIndex += "Months: ".Length;
                int endIndex = queryParameters.IndexOf(",", monthsIndex);

                if (endIndex == -1)
                {
                    endIndex = queryParameters.Length;
                }

                monthsValue = queryParameters.Substring(monthsIndex, endIndex - monthsIndex).Trim();
            }
            return monthsValue;
        }
    }

    public static class DynamicExtensions
    {
        public static object? GetValue(this object dynamicObject, string fieldName)
        {
            return dynamicObject.GetType().GetProperty(fieldName).GetValue(dynamicObject, null);
        }

        public static Dictionary<string, object> DynamicToDictionary(dynamic dynObj)
        {
            var dictionary = new Dictionary<string, object>();
            foreach (PropertyDescriptor propertyDescriptor in TypeDescriptor.GetProperties(dynObj))
            {
                object obj = propertyDescriptor.GetValue(dynObj);
                dictionary.Add(propertyDescriptor.Name, obj);
            }
            return dictionary;
        }
    }

    public static class _Logger
    {

        public static string GetErrorMessage(string? controllerName, string message)
        {
            return $"\n\n------------------------------------------------ \nPath: [{controllerName}] \n" + message + "\n------------------------------------------------ \n";
        }
    }

    public static class PDFHelper
    {

        public static GlobalSettings GlobalSettings()
        {
            return new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                DPI = 320,
                Margins = new MarginSettings { Left = 5, Right = 5 },
                DocumentTitle = "PDF Report"
            };
        }

        public static ObjectSettings ObjectSettings(ref string HTMLContent, string ReportName)
        {
            return new ObjectSettings
            {
                PagesCount = true,
                HtmlContent = HTMLContent,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                //HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = ReportName, Line = false, Spacing = 5 },
                FooterSettings = { FontName = "time new roman", FontSize = 9, Center = Client.COMPANY_NAME + "\nSoftware Developed by NEXT ALGO", Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
            };
        }

        public static HtmlToPdfDocument HtmlToPdfDocument(ref string HTMLContent, string ReportName)
        {
            return new HtmlToPdfDocument
            {
                GlobalSettings = GlobalSettings(),
                Objects = { ObjectSettings(ref HTMLContent, ReportName) }
            };
        }



    }

    public static class _FinancialYear
    {
        public static DateTime GetStartingDate(string financialYear)
        {

            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                return new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);
            }
            else
            {
                return new DateTime(int.Parse(financialYear), 1, 1).AddDays(-1);
            }

        }
        public static DateTime GetEndingDate(string financialYear)
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                return new DateTime(int.Parse(_parts[1]), 6, 30);
            }
            else
            {
                return new DateTime(int.Parse(financialYear), 12, 31);
            }
        }

        public static string GetCurrentFinancialYear()
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                if (DateTime.Today.Month >= 7 && DateTime.Today.Month <= 12)
                    return DateTime.Today.ToString("yyyy") + "-" + DateTime.Today.AddYears(1).ToString("yyyy");
                else
                    return DateTime.Today.AddYears(-1).ToString("yyyy") + "-" + DateTime.Today.ToString("yyyy");
            }
            else
            {
                return DateTime.Today.ToString("yyyy");
            }
        }
        public static string GetCurrentFinancialYearFromDate(DateTime dateTime)
        {
            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                if (dateTime.Month >= 7 && dateTime.Month <= 12)
                    return dateTime.ToString("yyyy") + "-" + dateTime.AddYears(1).ToString("yyyy");
                else
                    return dateTime.AddYears(-1).ToString("yyyy") + "-" + dateTime.ToString("yyyy");
            }
            else
            {
                return dateTime.ToString("yyyy");
            }
        }

        public static string GetPreviousFinancialYear(string financialYear)
        {

            if (Constants.IS_TAX_YEAR_REQUIRED)
            {
                var _parts = financialYear.Split('-');
                if (_parts.Count() != 2)
                    throw new Exception("Invalid Financial Year!");

                var PreviousYearDate = new DateTime(int.Parse(_parts[0]), 7, 1).AddDays(-1);

                if (PreviousYearDate.Month >= 7 && PreviousYearDate.Month <= 12)
                    return PreviousYearDate.ToString("yyyy") + "-" + PreviousYearDate.AddYears(1).ToString("yyyy");
                else
                    return PreviousYearDate.AddYears(-1).ToString("yyyy") + "-" + PreviousYearDate.ToString("yyyy");
            }
            else
            {
                var PreviousYearDate = new DateTime(int.Parse(financialYear), 1, 1).AddDays(-1);
                return PreviousYearDate.ToString("yyyy");
            }

        }
    }

    public class PermissionStringToBoolArrayConverter : IValueConverter<string, bool[]>
    {
        public bool[] Convert(string sourceMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(sourceMember)) return Array.Empty<bool>();

            var _tempArray = sourceMember.Split(",");
            bool[] _result = new bool[_tempArray.Length];
            for (int i = 0; i < _tempArray.Length; i++)
            {
                _result[i] = System.Convert.ToBoolean(_tempArray[i].Trim().ToLower());
            }
            return _result;
        }
    }
}
