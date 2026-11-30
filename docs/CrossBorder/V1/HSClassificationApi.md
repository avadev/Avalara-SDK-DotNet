# Avalara.SDK.Api.CrossBorder.V1.HSClassificationApi

All URIs are relative to *https://trade.api.sbx.avalara.com*

Method | HTTP request | Description
------------- | ------------- | -------------
[**ClassifyProduct**](HSClassificationApi.md#classifyproduct) | **POST** /api/v1/trade/hs-classifications | Classify a product description to an HS code


<a name="classifyproduct"></a>
# **ClassifyProduct**
> ClassificationResponse ClassifyProduct (ClassifyProductRequestSdk requestParameters)

Classify a product description to an HS code

Returns the most likely tariff code for a product description, in the destination country's own tariff system. 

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
    public class ClassifyProductExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.Environment = AvalaraEnvironment.Sandbox;
            config.BearerToken = "<Your Bearer Token>";
            
            ApiClient apiClient= new ApiClient(config);
            
            var apiInstance = new HSClassificationApi(apiClient);
            var requestParameters = new ClassifyProductRequestSdk();
            requestParameters.ClassificationRequest = new ClassificationRequest(); // ClassificationRequest | 
            requestParameters.XCorrelationID = 6b1f2e40-9c3a-4d55-8a21-0f7c9b2d1e88;  // string | Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the `X-Correlation-ID` response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  (optional) 
            requestParameters.XAvalaraClient = AcmeCommerce; 3.2.0; AvalaraNetClient; 24.1.0; ACME-WEB-01;  // string | Optional caller identification, used for support diagnostics and usage analytics.  Convention is `AppName; AppVersion; Adapter; AdapterVersion; MachineName` — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  (optional) 

            try
            {
                // Classify a product description to an HS code
                ClassificationResponse result = apiInstance.ClassifyProduct(requestParameters);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling HSClassificationApi.ClassifyProduct: " + e.Message );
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
 **ClassificationRequest** | [**ClassificationRequest**](ClassificationRequest.md)|  | 
 **XCorrelationID** | **string**| Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the &#x60;X-Correlation-ID&#x60; response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  | [optional] 
 **XAvalaraClient** | **string**| Optional caller identification, used for support diagnostics and usage analytics.  Convention is &#x60;AppName; AppVersion; Adapter; AdapterVersion; MachineName&#x60; — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  | [optional] 

### Return type

[**ClassificationResponse**](ClassificationResponse.md)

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

