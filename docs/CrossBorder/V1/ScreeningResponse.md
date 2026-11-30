# Avalara.SDK.Model.CrossBorder.V1.ScreeningResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Decision** | **ScreeningDecision** | The **most severe** decision across every party in &#x60;results&#x60; — &#x60;block&#x60; if any party is blocked, otherwise &#x60;review&#x60; if any needs review, otherwise &#x60;clear&#x60;.  Provided so a caller can gate a shipment on one field. It is a roll-up, not a substitute for reading &#x60;results&#x60;: a &#x60;review&#x60; here does not say which party caused it, and a reviewer needs the per-party detail to adjudicate.  | 
**Results** | [**List&lt;ScreeningResult&gt;**](ScreeningResult.md) | One entry per requested party, in request order.  | 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

