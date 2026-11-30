# Avalara.SDK.Api.CrossBorder.V1.WeightEstimatesApi

All URIs are relative to *https://trade.api.sbx.avalara.com*

Method | HTTP request | Description
------------- | ------------- | -------------
[**PredictWeight**](WeightEstimatesApi.md#predictweight) | **POST** /api/v1/trade/weight-predictions | Estimate a weight range for a product


<a name="predictweight"></a>
# **PredictWeight**
> WeightPredictionResponse PredictWeight (PredictWeightRequestSdk requestParameters)

Estimate a weight range for a product

Estimates the net weight range of a product from its description. Use it to fill `items[].weight` on `/api/v1/trade/calculations` when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the `unit` you request (`g` = kg × 1000). `unit` changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Avalara.SDK.Api.CrossBorder.V1;
using Avalara.SDK.Client;
using Avalara.SDK.Model.CrossBorder.V1;

namespace Example
{
    public class PredictWeightExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.Environment = AvalaraEnvironment.Sandbox;
            config.BearerToken = "<Your Bearer Token>";
            
            ApiClient apiClient= new ApiClient(config);
            
            var apiInstance = new WeightEstimatesApi(apiClient);
            var requestParameters = new PredictWeightRequestSdk();
            requestParameters.WeightPredictionRequest = new WeightPredictionRequest(); // WeightPredictionRequest | 
            requestParameters.XCorrelationID = 6b1f2e40-9c3a-4d55-8a21-0f7c9b2d1e88;  // string | Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the `X-Correlation-ID` response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  (optional) 
            requestParameters.XAvalaraClient = AcmeCommerce; 3.2.0; AvalaraNetClient; 24.1.0; ACME-WEB-01;  // string | Optional caller identification, used for support diagnostics and usage analytics.  Convention is `AppName; AppVersion; Adapter; AdapterVersion; MachineName` — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  (optional) 

            try
            {
                // Estimate a weight range for a product
                WeightPredictionResponse result = apiInstance.PredictWeight(requestParameters);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WeightEstimatesApi.PredictWeight: " + e.Message );
                Debug.Print("Status Code: "+ e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

### Request Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **WeightPredictionRequest** | [**WeightPredictionRequest**](WeightPredictionRequest.md)|  | 
 **XCorrelationID** | **string**| Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the &#x60;X-Correlation-ID&#x60; response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  | [optional] 
 **XAvalaraClient** | **string**| Optional caller identification, used for support diagnostics and usage analytics.  Convention is &#x60;AppName; AppVersion; Adapter; AdapterVersion; MachineName&#x60; — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  | [optional] 

### Return type

[**WeightPredictionResponse**](WeightPredictionResponse.md)

### Authorization

[licenseKey](../../../README.md#licenseKey), [bearerAuth](../../../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Success. |  * X-Correlation-ID -  <br>  |
| **400** |  |  -  |
| **401** |  |  -  |
| **403** |  |  -  |
| **405** |  |  -  |
| **406** |  |  -  |
| **415** |  |  -  |
| **422** |  |  -  |
| **429** |  |  -  |
| **500** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../../README.md#documentation-for-models) [[Back to README]](../../../README.md)

