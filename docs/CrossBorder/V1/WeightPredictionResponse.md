# Avalara.SDK.Model.CrossBorder.V1.WeightPredictionResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Unit** | **string** | Unit of &#x60;weightRange.min&#x60; and &#x60;weightRange.max&#x60;, echoing the requested &#x60;unit&#x60;. Scopes the whole response; not nested inside &#x60;weightRange&#x60;. The underlying estimate is in kilograms (kg) and converted to this unit.  | 
**Basis** | **string** | An estimate. Must be replaced by an actual measurement before a declaration.  | 
**WeightRange** | [**WeightRange**](WeightRange.md) |  | 
**Confidence** | **decimal** | A value from &#x60;0&#x60; to &#x60;1&#x60; inclusive, always returned to 2 decimal places.  Ranked and comparable within a single response, but not a calibrated probability: values do not sum to 1 and should not be treated as likelihoods.  | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

