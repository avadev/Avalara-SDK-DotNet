# Avalara.SDK.Model.CrossBorder.V1.PricePredictionResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Currency** | **string** | ISO 4217. Defaults to &#x60;USD&#x60; when omitted. | [default to "USD"]
**Basis** | **string** | Not a transaction value. Must not be used as a declared value on a customs entry.  | 
**Unit** | **string** | What the range is priced per — an item, a pack, or a kilogram. | [optional] [default to UnitEnum.PerItem]
**PriceRange** | [**PriceRange**](PriceRange.md) |  | 
**Confidence** | **decimal** | A value from &#x60;0&#x60; to &#x60;1&#x60; inclusive, always returned to 2 decimal places.  Ranked and comparable within a single response, but not a calibrated probability: values do not sum to 1 and should not be treated as likelihoods.  | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

