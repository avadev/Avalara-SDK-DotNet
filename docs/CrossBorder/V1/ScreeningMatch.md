# Avalara.SDK.Model.CrossBorder.V1.ScreeningMatch

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**SourceListCode** | **string** | Identifier of the list the match came from — the only provenance available per match. No enumeration of the lists consulted is returned, so a &#x60;clear&#x60; result does not state what was searched.  | 
**MatchedEntityName** | **string** | The name as it appears on the source list. Compare it against the submitted &#x60;name&#x60; to judge whether the match is genuine.  | 
**ConfidenceScore** | **int** | Match strength on a **0–100** scale — note this differs from the 0–1 &#x60;confidence&#x60; used by the prediction endpoints, and is passed through from the screening provider rather than rescaled.  Comparable between matches in the same response. The thresholds that map a score to &#x60;review&#x60; or &#x60;block&#x60; are applied server-side and are not returned, so a caller cannot tell how marginal a given decision was.  | 
**EntityType** | **string** | The listed entity&#39;s type as recorded by the source list. Not a closed enum: values vary by list and are passed through unmodified.  | 
**Programs** | **List&lt;string&gt;** | Sanctions or restriction programmes the listed entity is designated under.  | [optional] 
**Addresses** | [**List&lt;ScreeningAddress&gt;**](ScreeningAddress.md) | Addresses recorded against the listed entity. Often the fastest way for a reviewer to dismiss a false positive on a common name.  | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

