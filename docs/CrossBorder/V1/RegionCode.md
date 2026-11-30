# Avalara.SDK.Model.CrossBorder.V1.RegionCode
ISO 3166-2 subdivision code without the country prefix — `QC`, not `CA-QC`.  The enum is the closed set of Canadian provinces and territories plus US states and the District of Columbia. US outlying territories (`PR`, `VI`, `GU`, `AS`, `MP`) are not included; they operate separate tax regimes and are out of scope.  No code is shared between the two countries, but validity is still country-dependent: for a `US` or `CA` destination the value must be one of that country's codes, matched case-insensitively and ignoring surrounding spaces (`on` is read as `ON`). Anything else is rejected with `400 invalidDestinationRegion` — the other country's code (`NY` with `CA`), a country-prefixed code (`CA-ON`), or an unknown one. The enum alone cannot express that constraint, so it is enforced server-side. For any other destination the field must be absent; see `destinationRegion`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

