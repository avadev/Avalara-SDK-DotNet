# Avalara.SDK.Model.CrossBorder.V1.CalculationResponseItem

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LineNumber** | **int** | 1-based, matching request item order. | 
**HsCode** | **string** | A tariff code, digits only, no separators. Either the 6-digit HS2022 subheading or a longer code in a destination&#39;s own tariff system — 10 digits for Canada (&#x60;CTCA&#x60;) and the US (&#x60;HTS&#x60;), 8 in some others.  Classifications return codes at their native length, untrimmed, and every &#x60;hsCode&#x60; input accepts that same range, so a code from one call can be passed straight to the next. The national code is worth keeping: a duty rate is set against that line, and a 6-digit subheading leaves the line to be chosen by whoever prices it.  | [optional] 
**ItemValue** | **string** | Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component.  | 
**CostComponents** | [**List&lt;CostComponent&gt;**](CostComponent.md) | All duties, taxes, and fees assessed on this line, in **computation order**. Order is significant: a component assessed on a base that includes an earlier component appears after it, which is how tax-on-duty cascades are represented.  The array is dynamic. Its length and contents vary by destination — a single federal tax in one market, federal plus provincial in another, plus brokerage and disbursement fees where applicable. Callers must not assume a fixed set, and must not index positionally; group by &#x60;type&#x60;.  An empty array is valid and means nothing was assessed — under a de minimis threshold, for example.  | 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

