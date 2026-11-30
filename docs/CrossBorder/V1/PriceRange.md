# Avalara.SDK.Model.CrossBorder.V1.PriceRange

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Min** | **string** | Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component.  | 
**Max** | **string** | Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component.  | 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

