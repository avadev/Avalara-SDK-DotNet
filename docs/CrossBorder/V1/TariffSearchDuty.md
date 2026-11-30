# Avalara.SDK.Model.CrossBorder.V1.TariffSearchDuty
Absent when no duty rate was found for the code. Restrictions are still reported.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CalculationBasis** | **string** | What the duty is assessed on, for example &#x60;CIF&#x60; or &#x60;FOB&#x60;. | [optional] 
**Mfn** | [**TariffSearchRate**](TariffSearchRate.md) |  | [optional] 
**HasPunitiveRate** | **bool** |  | [optional] 
**PunitiveRates** | [**List&lt;TariffSearchPunitiveRate&gt;**](TariffSearchPunitiveRate.md) |  | [optional] 
**HasFTARate** | **bool** |  | [optional] 
**FtaRates** | [**List&lt;TariffSearchFtaRate&gt;**](TariffSearchFtaRate.md) |  | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

