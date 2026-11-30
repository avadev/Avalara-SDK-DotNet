# Avalara.SDK.Model.CrossBorder.V1.Restriction

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;.  | [optional] 
**Regulation** | **string** | How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it.  | 
**Description** | **string** |  | 
**Authority** | **string** | Issuing or enforcing authority. | [optional] 
**Reference** | **string** | Link to the authoritative source. | [optional] 
**RecordType** | **string** | The kind of record this entry is, which decides which of the detail fields below are filled — for example a PGA determination or a UFLPA (forced-labour) risk record. Not a closed list: new values may appear. An ordinary restriction is &#x60;RESTRICTION_RULE&#x60;, or has no &#x60;recordType&#x60;; treat both the same way.  | [optional] 
**PgaCode** | **string** | The agency&#39;s own ACE flag code for this determination (for example &#x60;FD3&#x60;).  | [optional] 
**ProgramCode2** | **string** | The agency&#39;s program code for this determination. | [optional] 
**ProgramLabel1** | **string** | The agency&#39;s program name. | [optional] 
**ProgramLabel2** | **string** | A secondary program name, when the agency has one. | [optional] 
**PgaApplicability** | **string** | Whether the agency requirement applies to this product. | [optional] 
**WhySelected** | **string** | Why this requirement was matched to the product. | [optional] 
**WhatCouldChange** | **string** | What could change whether the requirement applies. | [optional] 
**WhenApply** | **string** | When the requirement applies. | [optional] 
**WhenDoNotApply** | **string** | When the requirement does not apply. | [optional] 
**QuestionsToAsk** | **string** | Questions to answer to confirm whether the requirement applies. | [optional] 
**ImporterAction** | **string** | What the importer must do to meet the requirement. | [optional] 
**PgaNotes** | **string** | Additional notes on the requirement. | [optional] 
**RiskLevel** | **string** | Risk level of the record, passed through as provided. Can appear on any &#x60;recordType&#x60;.  | [optional] 
**Sector** | **string** | The industry sector the record applies to. | [optional] 

[[Back to Model list]](../../../README.md#documentation-for-models) [[Back to API list]](../../../README.md#documentation-for-api-endpoints) [[Back to README]](../../../README.md)

