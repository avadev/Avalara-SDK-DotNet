# Avalara.SDK.Api.CrossBorder.V1.TariffSearchApi

All URIs are relative to *https://trade.api.sbx.avalara.com*

Method | HTTP request | Description
------------- | ------------- | -------------
[**SearchTariffs**](TariffSearchApi.md#searchtariffs) | **POST** /api/v1/trade/tariff-search | Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date


<a name="searchtariffs"></a>
# **SearchTariffs**
> List&lt;TariffSnapshot&gt; SearchTariffs (SearchTariffsRequestSdk requestParameters)

Get a product's duty rates, restrictions and trade-remedy orders by effective date

**Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use `POST /calculations` for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. `effectiveRate` gives the total as one fraction where a single fraction describes it; otherwise `effectiveRateFormula` states it.  Send `startDate` and `endDate` to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on `startDate`, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without `startDate` the window starts today; without `endDate` it runs through today. Omit both for a single snapshot at today's rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and `detail` always states the rule that was broken:  - `400 invalidRequest` for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not `YYYY-MM-DD`), an `endDate`   before `startDate`, an unknown `shipmentType`, or a `section232Parameters` that is not an   object. - `422 unknownCountry` for a country code that is not recognised. - `422 unknownHsCode` for an `hsCode` that is not in the destination's schedule. - `422 unsupportedRoute` for a well-formed request the lane cannot answer: `postal` outside   the US, or an `ftaName` that matches none of the product's FTA rates.  Requires tariff search access on the caller's account, which is separate from access to `POST /calculations`. Without it, the call is `403 forbidden`.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no `Location` header**. See *Stateless* in the introduction. 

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
    public class SearchTariffsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.Environment = AvalaraEnvironment.Sandbox;
            config.BearerToken = "<Your Bearer Token>";
            
            ApiClient apiClient= new ApiClient(config);
            
            var apiInstance = new TariffSearchApi(apiClient);
            var requestParameters = new SearchTariffsRequestSdk();
            requestParameters.TariffSearchRequest = new TariffSearchRequest(); // TariffSearchRequest | 
            requestParameters.XCorrelationID = 6b1f2e40-9c3a-4d55-8a21-0f7c9b2d1e88;  // string | Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the `X-Correlation-ID` response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  (optional) 
            requestParameters.XAvalaraClient = AcmeCommerce; 3.2.0; AvalaraNetClient; 24.1.0; ACME-WEB-01;  // string | Optional caller identification, used for support diagnostics and usage analytics.  Convention is `AppName; AppVersion; Adapter; AdapterVersion; MachineName` — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  (optional) 

            try
            {
                // Get a product's duty rates, restrictions and trade-remedy orders by effective date
                List<TariffSnapshot> result = apiInstance.SearchTariffs(requestParameters);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TariffSearchApi.SearchTariffs: " + e.Message );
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
 **TariffSearchRequest** | [**TariffSearchRequest**](TariffSearchRequest.md)|  | 
 **XCorrelationID** | **string**| Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the &#x60;X-Correlation-ID&#x60; response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended.  | [optional] 
 **XAvalaraClient** | **string**| Optional caller identification, used for support diagnostics and usage analytics.  Convention is &#x60;AppName; AppVersion; Adapter; AdapterVersion; MachineName&#x60; — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result.  | [optional] 

### Return type

[**List&lt;TariffSnapshot&gt;**](TariffSnapshot.md)

### Authorization

[licenseKey](../../../README.md#licenseKey), [bearerAuth](../../../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Dated snapshots in date order, starting at the window&#39;s first date. |  * X-Correlation-ID -  <br>  |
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

