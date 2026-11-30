# Avalara.SDK.Model.CrossBorder.V1.ClassificationResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DestinationCountry** | **string** | ISO 3166-1 alpha-2. | 
**Predictions** | [**List&lt;ClassificationPrediction&gt;**](ClassificationPrediction.md) | The most likely code. Currently at most one entry, and empty only when no code could be produced. It stays an array, highest confidence first, so returning more candidates later is not a contract change.  &#x60;mode: fast&#x60; does not reject text it cannot make sense of: even a string of random letters gets its best code, so &#x60;confidence&#x60; is the only sign the input was not understood. Treat a low confidence as a reason to review the code, not as an error the API would have raised.  | 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

