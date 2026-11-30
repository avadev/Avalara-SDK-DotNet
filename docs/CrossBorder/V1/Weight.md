# Avalara.SDK.Model.CrossBorder.V1.Weight
Net weight of the article — the goods alone, excluding packaging. This is the basis specific-rate duty is assessed on.  **Per single unit, not per line.** For `quantity: 2` and `value: 400, unit: g`, the line weighs 800 g in total. Stating it per unit keeps the field independent of `quantity`, and it is the form specific duty rates are expressed in. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Value** | **decimal** |  | 
**Unit** | **string** | Required and has no default. Stated explicitly because &#x60;g&#x60; and &#x60;kg&#x60; differ by a factor of 1000 on a value that feeds specific-rate duty, so an assumed unit is a silent misdeclaration rather than a rounding error.  | 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

