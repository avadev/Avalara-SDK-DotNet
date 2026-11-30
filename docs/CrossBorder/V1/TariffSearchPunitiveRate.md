# Avalara.SDK.Model.CrossBorder.V1.TariffSearchPunitiveRate

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Rate** | [**TariffSearchRate**](TariffSearchRate.md) |  | [optional] 
**AppliesUnderDeminimis** | **bool** |  | [optional] 
**HsCode99** | **string** | The Chapter 99 code for this punitive duty. | [optional] 
**RateLabel** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Applicability** | **string** | The duty types this punitive rate applies to. | [optional] 
**CalculationMethod** | **string** |  | [optional] 
**Stackable** | **bool** | Applied on top of all other duty components. | [optional] 
**TaxOnTax** | **bool** | Compounded rather than added. | [optional] 
**Notes** | **string** | How the rate was derived, for example from &#x60;section232Parameters&#x60;. | [optional] 
**Reliefs** | [**List&lt;TariffSearchPunitiveRelief&gt;**](TariffSearchPunitiveRelief.md) | Exemptions or overrides evaluated for this line. Present only when one was. | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

