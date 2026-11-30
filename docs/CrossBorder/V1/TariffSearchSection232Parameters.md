# Avalara.SDK.Model.CrossBorder.V1.TariffSearchSection232Parameters
Optional US Section 232 inputs. Each material key (`steel`, `aluminum`, `copper`, case-insensitive) gives that material's share of the product value and its origin; a `US` origin exempts that material. `auto` limits the auto tariffs to one category.  These values are not range-checked. Shares should be decimal fractions that total at most 1, and `auto` one of the listed categories, but a request outside those rules is answered with a rate rather than rejected — so check them before sending. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Auto** | **string** | &#x60;AUTO&#x60;, &#x60;HEAVYVEHICLE&#x60;, &#x60;HEAVYVEHICLEPARTS&#x60; or &#x60;BUSES&#x60;. | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

