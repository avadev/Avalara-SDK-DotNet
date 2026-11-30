/*
 * Avalara API Client Library
 * Avalara Cross-Border Trade API
 *
 * Integration tests for the CrossBorder V1 APIs.
 */

using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;
using Newtonsoft.Json;

using Avalara.SDK.Client;
using Avalara.SDK.Helpers;
using Avalara.SDK.Api.CrossBorder.V1;
using Avalara.SDK.Model.CrossBorder.V1;

namespace Avalara.SDK.Test.Api
{
    /// <summary>
    /// Integration tests for the Cross-Border Trade API.
    /// </summary>
    /// <remarks>
    /// Requires BEARER_TOKEN_CROSSBORDER. CROSSBORDER_ENVIRONMENT selects the target
    /// (Sandbox, QA, DEV, Production) and defaults to Sandbox.
    /// </remarks>
    public class CrossBorderTests : IDisposable
    {
        private const string AvalaraClient = "SdkIntegrationTests; 1.0";
        private readonly ApiClient apiClient;

        public CrossBorderTests()
        {
            var root = Directory.GetCurrentDirectory();
            var srcSegment = Path.DirectorySeparatorChar + "src" + Path.DirectorySeparatorChar;
            var basePath = root.Split(new string[] { srcSegment }, StringSplitOptions.None)[0];
            DotEnv.Load(Path.Combine(basePath, ".env"));

            Configuration configuration = new Configuration
            {
                Environment = Enum.TryParse<AvalaraEnvironment>(System.Environment.GetEnvironmentVariable("CROSSBORDER_ENVIRONMENT"), true, out var env) ? env : AvalaraEnvironment.Sandbox,
                BearerToken = System.Environment.GetEnvironmentVariable("BEARER_TOKEN_CROSSBORDER"),
                AppName = "Test",
                AppVersion = "1.0",
                MachineName = "LocalBox",
                Timeout = 30000
            };

            apiClient = new ApiClient(configuration);
        }

        public void Dispose()
        {
            // Nothing to clean up: every Cross-Border call is stateless.
        }

        private static T FromJson<T>(string json) => JsonConvert.DeserializeObject<T>(json);

        [Fact]
        public async Task ClassifyProductTest()
        {
            var api = new HSClassificationApi(apiClient);
            var response = await api.ClassifyProductAsync(new ClassifyProductRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                ClassificationRequest = FromJson<ClassificationRequest>(@"{
                    ""title"": ""Cotton dress"",
                    ""description"": ""Women's sleeveless knee-length dress, 95% cotton, knitted jersey"",
                    ""destinationCountry"": ""US"",
                    ""categoryPaths"": [""Apparel > Women > Dresses""]
                }")
            });

            Assert.NotNull(response);
            Assert.Equal("US", response.DestinationCountry);
            Assert.NotEmpty(response.Predictions);
        }

        [Fact]
        public async Task CalculateLandedCostTest()
        {
            var api = new DutiesAndTaxesApi(apiClient);
            var response = await api.CalculateLandedCostAsync(new CalculateLandedCostRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                CalculationRequest = FromJson<CalculationRequest>(@"{
                    ""destinationCountry"": ""US"",
                    ""destinationRegion"": ""NY"",
                    ""shipFrom"": ""CN"",
                    ""currency"": ""USD"",
                    ""shippingCost"": ""25.00"",
                    ""items"": [{
                        ""hsCode"": ""8471300100"",
                        ""quantity"": 1,
                        ""unitValue"": ""899.00"",
                        ""countryOfOrigin"": ""CN"",
                        ""commodity"": { ""title"": ""Laptop"" }
                    }]
                }")
            });

            Assert.NotNull(response);
            Assert.Equal("USD", response.Currency);
            Assert.NotEmpty(response.Items);
            Assert.NotNull(response.CostComponents);
        }

        [Fact]
        public async Task CheckRestrictionsTest()
        {
            var api = new RestrictionsApi(apiClient);
            var response = await api.CheckRestrictionsAsync(new CheckRestrictionsRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                RestrictionRequest = FromJson<RestrictionRequest>(@"{
                    ""destinationCountry"": ""US"",
                    ""countryOfOrigin"": ""IN"",
                    ""hsCode"": ""0306170041"",
                    ""commodity"": { ""title"": ""Frozen peeled farmed whiteleg shrimp"" }
                }")
            });

            Assert.NotNull(response);
            Assert.NotNull(response.Restrictions);
        }

        [Fact]
        public async Task ScreenPartiesTest()
        {
            var api = new ScreeningsApi(apiClient);
            var response = await api.ScreenPartiesAsync(new ScreenPartiesRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                ScreeningRequest = FromJson<ScreeningRequest>(@"{
                    ""parties"": [
                        { ""name"": ""Oliver Carter"", ""partyType"": ""person"", ""country"": ""GB"",
                          ""addresses"": [{ ""addressRaw"": ""10 Example Square, London, EC2A 1AF"", ""countryCode"": ""GB"" }] },
                        { ""name"": ""Example Logistics Ltd"", ""partyType"": ""org"", ""country"": ""GB"",
                          ""addresses"": [{ ""addressRaw"": ""10 Example Square, London, EC2A 1AF"", ""countryCode"": ""GB"" }] }
                    ]
                }")
            });

            Assert.NotNull(response);
            Assert.Equal(2, response.Results.Count);
        }

        [Fact]
        public async Task PredictCountryOfOriginTest()
        {
            var api = new CountryOfOriginApi(apiClient);
            var response = await api.PredictCountryOfOriginAsync(new PredictCountryOfOriginRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                CooPredictionRequest = FromJson<CooPredictionRequest>(@"{
                    ""commodity"": {
                        ""title"": ""Espresso machine"",
                        ""description"": ""Electric pump espresso machine, 15 bar, with steam wand, household use""
                    }
                }")
            });

            Assert.NotNull(response);
            Assert.NotEmpty(response.Predictions);
        }

        [Fact]
        public async Task PredictPriceTest()
        {
            var api = new PriceEstimatesApi(apiClient);
            var response = await api.PredictPriceAsync(new PredictPriceRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                PricePredictionRequest = FromJson<PricePredictionRequest>(@"{
                    ""commodity"": {
                        ""title"": ""Wireless earbuds"",
                        ""description"": ""True wireless Bluetooth earbuds with charging case and noise cancellation""
                    },
                    ""destinationCountry"": ""US"",
                    ""currency"": ""USD""
                }")
            });

            Assert.NotNull(response);
            Assert.Equal("USD", response.Currency);
            Assert.NotNull(response.PriceRange.Min);
            Assert.NotNull(response.PriceRange.Max);
        }

        [Fact]
        public async Task PredictWeightTest()
        {
            var api = new WeightEstimatesApi(apiClient);
            var response = await api.PredictWeightAsync(new PredictWeightRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                WeightPredictionRequest = FromJson<WeightPredictionRequest>(@"{
                    ""commodity"": { ""title"": ""Laptop"", ""description"": ""14-inch laptop with aluminum chassis"" },
                    ""unit"": ""kg""
                }")
            });

            Assert.NotNull(response);
            Assert.Equal(WeightPredictionResponse.UnitEnum.Kg, response.Unit);
            Assert.NotNull(response.WeightRange);
        }

        [Fact]
        public async Task EnhanceDescriptionTest()
        {
            var api = new DescriptionsApi(apiClient);
            var response = await api.EnhanceDescriptionAsync(new EnhanceDescriptionRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                DescriptionEnhanceRequest = FromJson<DescriptionEnhanceRequest>(@"{
                    ""title"": ""Cotton dress"",
                    ""description"": ""dress cotton womens knee length""
                }")
            });

            Assert.NotNull(response);
            Assert.False(string.IsNullOrEmpty(response.EnhancedDescription));
        }

        [Fact]
        public async Task SearchTariffsTest()
        {
            var api = new TariffSearchApi(apiClient);
            var response = await api.SearchTariffsAsync(new SearchTariffsRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                TariffSearchRequest = FromJson<TariffSearchRequest>(@"{
                    ""shipFrom"": ""VN"",
                    ""destinationCountry"": ""MY"",
                    ""countryOfOrigin"": ""VN"",
                    ""hsCode"": ""7210702900"",
                    ""title"": ""Coated steel sheet""
                }")
            });

            Assert.NotNull(response);
            Assert.NotEmpty(response);
            Assert.Equal("MY", response[0].DestinationCountry);
        }

        [Fact]
        public async Task SearchTariffsReversedDateWindowReturns400Test()
        {
            var api = new TariffSearchApi(apiClient);
            var ex = await Assert.ThrowsAsync<ApiException>(() => api.SearchTariffsAsync(new SearchTariffsRequestSdk
            {
                XCorrelationID = Guid.NewGuid().ToString(),
                XAvalaraClient = AvalaraClient,
                TariffSearchRequest = FromJson<TariffSearchRequest>(@"{
                    ""shipFrom"": ""CN"",
                    ""destinationCountry"": ""US"",
                    ""hsCode"": ""8471300100"",
                    ""startDate"": ""2026-06-01"",
                    ""endDate"": ""2026-01-01""
                }")
            }));

            Assert.Equal(400, ex.ErrorCode);
        }
    }
}
