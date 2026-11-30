# Avalara.SDK.Model.CrossBorder.V1.TariffSnapshot
One dated tariff snapshot for the product, returned whole; the response is an array of these in date order, starting at the window's first date. The request fields are echoed; everything else is as of `effectiveDate`.  `cvds` and `adds` are present only when `hasCVD` and `hasADD` are `true`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ShipFrom** | **string** |  | [optional] 
**DestinationCountry** | **string** |  | [optional] 
**CountryOfOrigin** | **string** |  | [optional] 
**HsCode** | **string** | The code the snapshot was computed for, with any separators removed. | [optional] 
**Title** | **string** |  | [optional] 
**ManufacturerName** | **string** |  | [optional] 
**ShipmentType** | **string** |  | [optional] 
**EffectiveDate** | **DateTime** | The effective date this snapshot describes. | [optional] 
**EffectiveRate** | **string** | Total ad valorem duty as a decimal-fraction string (&#x60;\&quot;0.15\&quot;&#x60; is 15%): MFN, punitive and, where they apply, CVD/ADD. With &#x60;preferenceProgramApplicable&#x60;, it is only the selected FTA rate. With &#x60;postal&#x60;, it is only the punitive rates. Absent when a per-unit duty applies, since no single percentage then describes the duty.  | [optional] 
**EffectiveRateFormula** | **string** | How &#x60;effectiveRate&#x60; was assembled from the components below. | [optional] 
**Duty** | [**TariffSearchDuty**](TariffSearchDuty.md) |  | [optional] 
**HasRestrictions** | **bool** |  | [optional] 
**HasPGA** | **bool** | Whether a partner government agency requirement applies at the destination. | [optional] 
**Restrictions** | [**List&lt;TariffSearchRestriction&gt;**](TariffSearchRestriction.md) |  | [optional] 
**HasCVD** | **bool** |  | [optional] 
**Cvds** | [**List&lt;TariffSearchCvdAdd&gt;**](TariffSearchCvdAdd.md) | Countervailing duty orders that cover the product. | [optional] 
**HasADD** | **bool** |  | [optional] 
**Adds** | [**List&lt;TariffSearchCvdAdd&gt;**](TariffSearchCvdAdd.md) | Anti-dumping duty orders that cover the product. | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

