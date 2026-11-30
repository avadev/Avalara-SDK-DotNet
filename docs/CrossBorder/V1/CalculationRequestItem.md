# Avalara.SDK.Model.CrossBorder.V1.CalculationRequestItem

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**HsCode** | **string** | A tariff code, digits only, no separators. Either the 6-digit HS2022 subheading or a longer code in a destination&#39;s own tariff system — 10 digits for Canada (&#x60;CTCA&#x60;) and the US (&#x60;HTS&#x60;), 8 in some others.  Classifications return codes at their native length, untrimmed, and every &#x60;hsCode&#x60; input accepts that same range, so a code from one call can be passed straight to the next. The national code is worth keeping: a duty rate is set against that line, and a 6-digit subheading leaves the line to be chosen by whoever prices it.  | [optional] 
**Quantity** | **int** |  | 
**UnitValue** | **string** | Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component.  | 
**CountryOfOrigin** | **string** | ISO 3166-1 alpha-2. | [optional] 
**PreferenceProgramApplicable** | **bool** | Enables Free Trade Agreement (FTA) rates when &#x60;countryOfOrigin&#x60; is supplied. &#x60;true&#x60; enables preference-program eligibility and &#x60;false&#x60; disables it. Optional; omitting it is the same as &#x60;false&#x60;.  | [optional] 
**Weight** | [**Weight**](Weight.md) | Required for specific-rate duty lines. See &#x60;/api/v1/trade/weight-predictions&#x60;. | [optional] 
**Commodity** | [**Commodity**](Commodity.md) | **Required when &#x60;hsCode&#x60; is absent**, and optional when it is present. When supplied, &#x60;title&#x60; is mandatory; &#x60;description&#x60; is optional.  Without a code this is what the line is classified from, so &#x60;description&#x60; is worth supplying — chapter 61 versus 62 turns on knitted versus woven. With a code it does not alter the computation, which resolves from &#x60;hsCode&#x60;, &#x60;countryOfOrigin&#x60;, and the declared values. Keep it in your own record of the call: it is what ties a stored result back to the goods it was produced for.  A description contradicting a supplied &#x60;hsCode&#x60; is not reported back — the code is used as given.  | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

