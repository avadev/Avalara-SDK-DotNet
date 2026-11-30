/*
 * AvaTax Software Development Kit for C#
 *
 * (c) 2004-2022 Avalara, Inc.
 *
 * For the full copyright and license information, please view the LICENSE
 * file that was distributed with this source code.
 *
 * Avalara Cross-Border Trade API
 *
 * The Avalara Cross-Border Trade API lets you build trade compliance into your own systems.  Nine cross-border trade compliance capabilities — classification, landed cost, restrictions, denied-party screening, country-of-origin / price / weight estimates, description enhancement, and tariff search — all under `/api/v1/trade/`.  ## Endpoint shapes  Each capability is exposed once, as **`POST {resource}`** (for example `POST /api/v1/trade/hs-classifications`). Every call is stateless compute: no resource is created, addressed, or retrievable. Errors are always RFC 9457 `application/problem+json`.  ## Authentication  Every request must be authenticated, for an account that has the Cross-Border Trade API enabled. Two mechanisms are supported:  - **License Key**, recommended for server-to-server integrations. Send your Account ID and a   License Key: `Authorization: Basic <Base64Encoded(AccountID:LicenseKey)>`. See `licenseKey`. - Bearer Token Authentication with an Avalara Identity access token:   `Authorization: Bearer <token>`. See `bearerAuth`.  All requests must be sent over HTTPS. Credentials are environment-specific: sandbox credentials do not work against production. Missing or invalid credentials return `401`; valid credentials for an account without access return `403`.  ### License Key  - A License Key is a secret generated for your Avalara account. Together with the Account   ID it identifies the account, not a person, so calls keep working when users change or   reset their passwords. - The Account ID is the 10-digit number of your Avalara account. It is shown in the   Avalara portal and in the welcome email for the account. - An account can have several named License Keys. Use a separate key per integration so   each can be replaced on its own. - A key created in sandbox (`https://sandbox.admin.avalara.com`) works only against the   sandbox server. A key created in production (`https://admin.avalara.com`) works only   against the production server.  ### How to obtain a License Key  1. Sign in to the Avalara portal for the target environment with a user that has the    **Account Admin** role. Users without it can view the list of keys but cannot create one. 2. Go to **Settings > License and API keys** and generate a new key with a descriptive name    (30 characters or fewer, for example `Trade API - checkout`). 3. Copy the key immediately. It is shown only once and cannot be retrieved later; if it is    lost, create a new key. 4. If key generation is not offered for your account, contact your Avalara account manager.  A user with the Account Admin role can also manage keys through the AvaTax REST v2 API, authenticating with username and password:  - List keys (names and dates only, never values): `GET /api/v2/accounts/{accountId}/licensekeys` - Create a named key: `POST /api/v2/accounts/{accountId}/licensekey` with body   `{\"name\": \"<key name>\"}`. The value is returned once in the response. Creating a key does   not revoke existing keys. - Delete a named key: `DELETE /api/v2/accounts/{accountId}/licensekey/{licenseKeyName}`   (URL-encode the name). - Do not call `POST /api/v2/accounts/{accountId}/resetlicensekey` unless you mean to replace   the account's default key. It invalidates that key for every integration that uses it.  The AvaTax REST hosts are `https://sandbox-rest.avatax.com` (sandbox) and `https://rest.avatax.com` (production).  ### Using and verifying the key  - Example: Account ID `1234567890` and License Key `myLicenseKey` give   `Authorization: Basic MTIzNDU2Nzg5MDpteUxpY2Vuc2VLZXk=`. - Check a key before calling the Trade API with `GET /api/v2/utilities/ping` on the AvaTax   REST host using the same header. A valid key returns `\"authenticated\": true` and   `\"authenticationType\": \"AccountIdLicenseKey\"`. - A wrong, deleted or malformed key returns `401`. - Store the License Key in a secrets manager. Never embed it in client-side code (browser or   mobile apps), commit it to source control, or write it to logs. If a key is exposed,   create a new key, switch your integration to it, then delete the exposed key.  ## Versioning  Two independent version numbers appear in this document and they are not the same thing.  - **`/api/v1/`** in the path is the *contract* version. It changes only on a breaking change,   and a new major version is served alongside the old one. - **`info.version`** is the *document* revision. It advances whenever this specification is   edited — including additive, non-breaking changes — so it moves far more often than `v1`,   but starts aligned with it (`1.0.0`) rather than carrying an unrelated release number.  There is no per-request version header or query parameter. A caller integrates against `/api/v1/`. `info.version` is editorial metadata and should not be referenced by client code.  ## Standard HTTP headers  OpenAPI forbids declaring `Accept`, `Content-Type`, and `Authorization` as `parameters` (they are expressed through `content`, `responses`, and `securitySchemes` instead), so their handling is documented here rather than repeated per operation. All of the following apply uniformly to every operation.  | Header | Direction | Handling | |- --|- --|- --| | `Authorization` | request | Required on every operation. `Basic <Base64Encoded(AccountID:LicenseKey)>` (see `licenseKey`) or `Bearer <token>` (see `bearerAuth`). | | `Content-Type` | request | Required on `POST`. `application/json` is the only accepted request media type; anything else is rejected with `415`. | | `Accept` | request | Success is always `application/json`; errors are always `application/problem+json` regardless of `Accept`. An unsatisfiable `Accept` is rejected with `406`. | | `Accept-Encoding` | request | `gzip` and `deflate` are honoured; responses are otherwise uncompressed. | | `Accept-Language` | request | Accepted and ignored. Response text — including `message` and `title` — is English only. Country, region, and currency codes are locale-independent. | | `Accept-Charset` | request | Accepted and ignored. Responses are always UTF-8. | | `Date` | request | Accepted and ignored. Requests are not timestamp-validated; credential expiry is the only time-bound check. | | `X-Correlation-ID` | both | Optional on request, always present on response. See the parameter description. | | `X-Avalara-Client` | request | Optional caller identification for diagnostics. | | `Retry-After` | response | Present on `429` and `503`. | | `Prefer` | — | Not applicable. There is no asynchronous, partial, or minimal-return mode to select; every call is synchronous and returns its full result. | | `If-Match`, `If-None-Match`, `If-Range` | — | Not applicable. Nothing is stored, so there is no entity to version; no `ETag` or `Last-Modified` is issued and conditional requests would have nothing to compare against. |  ## Stateless  Every endpoint is stateless. No request or result is persisted, nothing is retrievable afterwards, and there are no resource identifiers. A response is the complete and only record of a call.  Consequently **no `POST` returns a `Location` header**, and none ever will. A `Location` header presupposes a created resource with a URI that can be fetched later; there is no such URI here. This is a deliberate, documented departure from the usual expectation that `POST` returns `201` plus `Location` — these operations compute, they do not create, which is also why their operation ids are not `create…`.  Callers who need an audit trail — classification rationale for a customs entry, evidence of denied-party due diligence, the basis of a duty figure — must store the request and response themselves, together with the time of the call. Nothing can be reconstructed from this API after the fact.  ## Legal scope  Results are informational. They are not a customs ruling, a compliance determination, or legal advice. The importer of record remains responsible for the accuracy of every declaration.  `coo-predictions`, `price-predictions`, and `weight-predictions` return statistical outputs, each labelled with a `basis` field, and must not supply declared values on a customs entry. Customs value must be the transaction value actually paid — not a market estimate. Origin must be substantiated by supplier documentation — not a statistical prior. A predicted weight must be replaced by a measurement before filing. 
 *

 * @author     Sachin Baijal <sachin.baijal@avalara.com>
 * @author     Jonathan Wenger <jonathan.wenger@avalara.com>
 * @copyright  2004-2022 Avalara, Inc.
 * @license    https://www.apache.org/licenses/LICENSE-2.0
 * @link       https://github.com/avadev/AvaTax-REST-V3-DotNet-SDK
 */


using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations;
using FileParameter = Avalara.SDK.Client.FileParameter;
using OpenAPIDateConverter = Avalara.SDK.Client.OpenAPIDateConverter;

namespace Avalara.SDK.Model.CrossBorder.V1
{
/// <summary>
    /// One assessed duty, tax, or fee.  &#x60;amount&#x60; is the assessed figure and is authoritative. The value it was assessed against is not returned, so &#x60;amount&#x60; cannot be recomputed client-side — notably, taxes in most VAT/GST regimes are assessed on the duty-paid value (goods plus allocated shipping, handling, insurance, and duty) rather than on &#x60;itemValue&#x60;, so a component&#39;s &#x60;rate&#x60; applied to &#x60;itemValue&#x60; will not reproduce it. 
    /// </summary>
    [DataContract(Name = "CostComponent")]
    public partial class CostComponent : IValidatableObject
    {
        /// <summary>
        /// Category discriminator. Sum by &#x60;type&#x60; to total duties, taxes, or fees independently.  &#x60;type&#x60; and &#x60;target&#x60; together are the machine-stable identity of a component wherever a target is present. Build grouping and ledger mapping on them, never on &#x60;name&#x60;. A flat fee carries no target and is identified by &#x60;type&#x60; alone. 
        /// </summary>
        /// <value>Category discriminator. Sum by &#x60;type&#x60; to total duties, taxes, or fees independently.  &#x60;type&#x60; and &#x60;target&#x60; together are the machine-stable identity of a component wherever a target is present. Build grouping and ledger mapping on them, never on &#x60;name&#x60;. A flat fee carries no target and is identified by &#x60;type&#x60; alone. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Enum Duty for value: duty
            /// </summary>
            [EnumMember(Value = "duty")]
            Duty = 1,

            /// <summary>
            /// Enum Tax for value: tax
            /// </summary>
            [EnumMember(Value = "tax")]
            Tax = 2,

            /// <summary>
            /// Enum Fee for value: fee
            /// </summary>
            [EnumMember(Value = "fee")]
            Fee = 3
        }


        /// <summary>
        /// Category discriminator. Sum by &#x60;type&#x60; to total duties, taxes, or fees independently.  &#x60;type&#x60; and &#x60;target&#x60; together are the machine-stable identity of a component wherever a target is present. Build grouping and ledger mapping on them, never on &#x60;name&#x60;. A flat fee carries no target and is identified by &#x60;type&#x60; alone. 
        /// </summary>
        /// <value>Category discriminator. Sum by &#x60;type&#x60; to total duties, taxes, or fees independently.  &#x60;type&#x60; and &#x60;target&#x60; together are the machine-stable identity of a component wherever a target is present. Build grouping and ledger mapping on them, never on &#x60;name&#x60;. A flat fee carries no target and is identified by &#x60;type&#x60; alone. </value>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public TypeEnum Type { get; set; }
        /// <summary>
        /// What this component was assessed against. Together with &#x60;type&#x60; it is the machine-stable identity of a component — &#x60;{type: tax, target: shipping}&#x60; is distinguishable from &#x60;{type: tax, target: goods}&#x60; without parsing &#x60;name&#x60;.  **Absent on a flat fee.** Brokerage and disbursement charges are fixed amounts assessed against no base at all, so the calculator supplies no target for them and none of the values below would be true. Treat its absence as \&quot;not assessed against anything\&quot; rather than as missing data — do not fall back to &#x60;goods&#x60;, which would assert a base the charge never had. Duties and taxes always carry one.  | &#x60;target&#x60; | Assessed on | |- --|- --| | &#x60;goods&#x60; | &#x60;itemValue&#x60; for this line | | &#x60;shipping&#x60; | The shipping cost allocated to this line | | &#x60;handling&#x60; | The handling cost allocated to this line | | &#x60;insurance&#x60; | The insurance cost allocated to this line | | &#x60;duty&#x60; | Duty already assessed on this line — a tax-on-duty cascade | | &#x60;shipment&#x60; | The shipment as a whole. Basket-level components only — never appears inside &#x60;items[]&#x60;. |  Several components of the same &#x60;type&#x60; may appear on one line with different targets: a destination taxing goods and freight separately returns two &#x60;type: tax&#x60; entries. Summing by &#x60;type&#x60; alone still gives the correct total; &#x60;target&#x60; is what lets a caller attribute the tax to the right cost element.  Shipment-level costs are allocated to lines pro-rata by &#x60;itemValue&#x60; before assessment, so a &#x60;shipping&#x60;-targeted component on a line reflects that line&#39;s allocated share, not the whole shipment&#39;s freight. 
        /// </summary>
        /// <value>What this component was assessed against. Together with &#x60;type&#x60; it is the machine-stable identity of a component — &#x60;{type: tax, target: shipping}&#x60; is distinguishable from &#x60;{type: tax, target: goods}&#x60; without parsing &#x60;name&#x60;.  **Absent on a flat fee.** Brokerage and disbursement charges are fixed amounts assessed against no base at all, so the calculator supplies no target for them and none of the values below would be true. Treat its absence as \&quot;not assessed against anything\&quot; rather than as missing data — do not fall back to &#x60;goods&#x60;, which would assert a base the charge never had. Duties and taxes always carry one.  | &#x60;target&#x60; | Assessed on | |- --|- --| | &#x60;goods&#x60; | &#x60;itemValue&#x60; for this line | | &#x60;shipping&#x60; | The shipping cost allocated to this line | | &#x60;handling&#x60; | The handling cost allocated to this line | | &#x60;insurance&#x60; | The insurance cost allocated to this line | | &#x60;duty&#x60; | Duty already assessed on this line — a tax-on-duty cascade | | &#x60;shipment&#x60; | The shipment as a whole. Basket-level components only — never appears inside &#x60;items[]&#x60;. |  Several components of the same &#x60;type&#x60; may appear on one line with different targets: a destination taxing goods and freight separately returns two &#x60;type: tax&#x60; entries. Summing by &#x60;type&#x60; alone still gives the correct total; &#x60;target&#x60; is what lets a caller attribute the tax to the right cost element.  Shipment-level costs are allocated to lines pro-rata by &#x60;itemValue&#x60; before assessment, so a &#x60;shipping&#x60;-targeted component on a line reflects that line&#39;s allocated share, not the whole shipment&#39;s freight. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum TargetEnum
        {
            /// <summary>
            /// Enum Goods for value: goods
            /// </summary>
            [EnumMember(Value = "goods")]
            Goods = 1,

            /// <summary>
            /// Enum Shipping for value: shipping
            /// </summary>
            [EnumMember(Value = "shipping")]
            Shipping = 2,

            /// <summary>
            /// Enum Handling for value: handling
            /// </summary>
            [EnumMember(Value = "handling")]
            Handling = 3,

            /// <summary>
            /// Enum Insurance for value: insurance
            /// </summary>
            [EnumMember(Value = "insurance")]
            Insurance = 4,

            /// <summary>
            /// Enum Duty for value: duty
            /// </summary>
            [EnumMember(Value = "duty")]
            Duty = 5,

            /// <summary>
            /// Enum Shipment for value: shipment
            /// </summary>
            [EnumMember(Value = "shipment")]
            Shipment = 6
        }


        /// <summary>
        /// What this component was assessed against. Together with &#x60;type&#x60; it is the machine-stable identity of a component — &#x60;{type: tax, target: shipping}&#x60; is distinguishable from &#x60;{type: tax, target: goods}&#x60; without parsing &#x60;name&#x60;.  **Absent on a flat fee.** Brokerage and disbursement charges are fixed amounts assessed against no base at all, so the calculator supplies no target for them and none of the values below would be true. Treat its absence as \&quot;not assessed against anything\&quot; rather than as missing data — do not fall back to &#x60;goods&#x60;, which would assert a base the charge never had. Duties and taxes always carry one.  | &#x60;target&#x60; | Assessed on | |- --|- --| | &#x60;goods&#x60; | &#x60;itemValue&#x60; for this line | | &#x60;shipping&#x60; | The shipping cost allocated to this line | | &#x60;handling&#x60; | The handling cost allocated to this line | | &#x60;insurance&#x60; | The insurance cost allocated to this line | | &#x60;duty&#x60; | Duty already assessed on this line — a tax-on-duty cascade | | &#x60;shipment&#x60; | The shipment as a whole. Basket-level components only — never appears inside &#x60;items[]&#x60;. |  Several components of the same &#x60;type&#x60; may appear on one line with different targets: a destination taxing goods and freight separately returns two &#x60;type: tax&#x60; entries. Summing by &#x60;type&#x60; alone still gives the correct total; &#x60;target&#x60; is what lets a caller attribute the tax to the right cost element.  Shipment-level costs are allocated to lines pro-rata by &#x60;itemValue&#x60; before assessment, so a &#x60;shipping&#x60;-targeted component on a line reflects that line&#39;s allocated share, not the whole shipment&#39;s freight. 
        /// </summary>
        /// <value>What this component was assessed against. Together with &#x60;type&#x60; it is the machine-stable identity of a component — &#x60;{type: tax, target: shipping}&#x60; is distinguishable from &#x60;{type: tax, target: goods}&#x60; without parsing &#x60;name&#x60;.  **Absent on a flat fee.** Brokerage and disbursement charges are fixed amounts assessed against no base at all, so the calculator supplies no target for them and none of the values below would be true. Treat its absence as \&quot;not assessed against anything\&quot; rather than as missing data — do not fall back to &#x60;goods&#x60;, which would assert a base the charge never had. Duties and taxes always carry one.  | &#x60;target&#x60; | Assessed on | |- --|- --| | &#x60;goods&#x60; | &#x60;itemValue&#x60; for this line | | &#x60;shipping&#x60; | The shipping cost allocated to this line | | &#x60;handling&#x60; | The handling cost allocated to this line | | &#x60;insurance&#x60; | The insurance cost allocated to this line | | &#x60;duty&#x60; | Duty already assessed on this line — a tax-on-duty cascade | | &#x60;shipment&#x60; | The shipment as a whole. Basket-level components only — never appears inside &#x60;items[]&#x60;. |  Several components of the same &#x60;type&#x60; may appear on one line with different targets: a destination taxing goods and freight separately returns two &#x60;type: tax&#x60; entries. Summing by &#x60;type&#x60; alone still gives the correct total; &#x60;target&#x60; is what lets a caller attribute the tax to the right cost element.  Shipment-level costs are allocated to lines pro-rata by &#x60;itemValue&#x60; before assessment, so a &#x60;shipping&#x60;-targeted component on a line reflects that line&#39;s allocated share, not the whole shipment&#39;s freight. </value>
        [DataMember(Name = "target", EmitDefaultValue = false)]
        public TargetEnum? Target { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="CostComponent" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CostComponent()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CostComponent" /> class.
        /// </summary>
        /// <param name="type">Category discriminator. Sum by &#x60;type&#x60; to total duties, taxes, or fees independently.  &#x60;type&#x60; and &#x60;target&#x60; together are the machine-stable identity of a component wherever a target is present. Build grouping and ledger mapping on them, never on &#x60;name&#x60;. A flat fee carries no target and is identified by &#x60;type&#x60; alone.  (required).</param>
        /// <param name="target">What this component was assessed against. Together with &#x60;type&#x60; it is the machine-stable identity of a component — &#x60;{type: tax, target: shipping}&#x60; is distinguishable from &#x60;{type: tax, target: goods}&#x60; without parsing &#x60;name&#x60;.  **Absent on a flat fee.** Brokerage and disbursement charges are fixed amounts assessed against no base at all, so the calculator supplies no target for them and none of the values below would be true. Treat its absence as \&quot;not assessed against anything\&quot; rather than as missing data — do not fall back to &#x60;goods&#x60;, which would assert a base the charge never had. Duties and taxes always carry one.  | &#x60;target&#x60; | Assessed on | |- --|- --| | &#x60;goods&#x60; | &#x60;itemValue&#x60; for this line | | &#x60;shipping&#x60; | The shipping cost allocated to this line | | &#x60;handling&#x60; | The handling cost allocated to this line | | &#x60;insurance&#x60; | The insurance cost allocated to this line | | &#x60;duty&#x60; | Duty already assessed on this line — a tax-on-duty cascade | | &#x60;shipment&#x60; | The shipment as a whole. Basket-level components only — never appears inside &#x60;items[]&#x60;. |  Several components of the same &#x60;type&#x60; may appear on one line with different targets: a destination taxing goods and freight separately returns two &#x60;type: tax&#x60; entries. Summing by &#x60;type&#x60; alone still gives the correct total; &#x60;target&#x60; is what lets a caller attribute the tax to the right cost element.  Shipment-level costs are allocated to lines pro-rata by &#x60;itemValue&#x60; before assessment, so a &#x60;shipping&#x60;-targeted component on a line reflects that line&#39;s allocated share, not the whole shipment&#39;s freight. .</param>
        /// <param name="name">Label for the specific duty, tax, or fee. Human-facing: wording may change and may be localised, so treat it as display text rather than an identifier. Use &#x60;type&#x60; and &#x60;target&#x60; to identify a component programmatically.  **Tax components are all named &#x60;TAX&#x60;.** The calculator exposes no tax name, so there is nothing to distinguish federal from provincial here — do not parse this field for &#x60;GST&#x60;, &#x60;HST&#x60; or &#x60;QST&#x60;, and do not show it as the sole label on a tax line. The two are still separable: they differ by &#x60;rate&#x60;, and a caller that needs to present them individually should derive its own wording from &#x60;target&#x60; and &#x60;rate&#x60;.  **Duty components** are named after the duty when the line carries a single one — for example &#x60;MFN Duty&#x60;. When the line&#39;s duty combines several duties (an MFN rate plus an additional duty such as Section 301 or Section 232), the one component holds their total and is named &#x60;Duty&#x60;. Use &#x60;/tariff-search&#x60; for the breakdown.  Fee names are passed through from the calculator.  (required).</param>
        /// <param name="rate">Ad valorem rate as a decimal fraction (&#x60;0.16&#x60; &#x3D; 16%). A decimal string, like &#x60;Money&#x60;: rates are operands in the duty and tax assessment, and binary floats cannot represent values such as &#x60;0.09975&#x60; exactly. .</param>
        /// <param name="amount">Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component.  (required).</param>
        public CostComponent(TypeEnum type = default(TypeEnum), TargetEnum? target = default(TargetEnum?), string name = default(string), string rate = default(string), string amount = default(string))
        {
            this.Type = type;
            // to ensure "name" is required (not null)
            if (name == null)
            {
                throw new ArgumentNullException("name is a required property for CostComponent and cannot be null");
            }
            this.Name = name;
            // to ensure "amount" is required (not null)
            if (amount == null)
            {
                throw new ArgumentNullException("amount is a required property for CostComponent and cannot be null");
            }
            this.Amount = amount;
            this.Target = target;
            this.Rate = rate;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        /// <summary>
        /// Label for the specific duty, tax, or fee. Human-facing: wording may change and may be localised, so treat it as display text rather than an identifier. Use &#x60;type&#x60; and &#x60;target&#x60; to identify a component programmatically.  **Tax components are all named &#x60;TAX&#x60;.** The calculator exposes no tax name, so there is nothing to distinguish federal from provincial here — do not parse this field for &#x60;GST&#x60;, &#x60;HST&#x60; or &#x60;QST&#x60;, and do not show it as the sole label on a tax line. The two are still separable: they differ by &#x60;rate&#x60;, and a caller that needs to present them individually should derive its own wording from &#x60;target&#x60; and &#x60;rate&#x60;.  **Duty components** are named after the duty when the line carries a single one — for example &#x60;MFN Duty&#x60;. When the line&#39;s duty combines several duties (an MFN rate plus an additional duty such as Section 301 or Section 232), the one component holds their total and is named &#x60;Duty&#x60;. Use &#x60;/tariff-search&#x60; for the breakdown.  Fee names are passed through from the calculator. 
        /// </summary>
        /// <value>Label for the specific duty, tax, or fee. Human-facing: wording may change and may be localised, so treat it as display text rather than an identifier. Use &#x60;type&#x60; and &#x60;target&#x60; to identify a component programmatically.  **Tax components are all named &#x60;TAX&#x60;.** The calculator exposes no tax name, so there is nothing to distinguish federal from provincial here — do not parse this field for &#x60;GST&#x60;, &#x60;HST&#x60; or &#x60;QST&#x60;, and do not show it as the sole label on a tax line. The two are still separable: they differ by &#x60;rate&#x60;, and a caller that needs to present them individually should derive its own wording from &#x60;target&#x60; and &#x60;rate&#x60;.  **Duty components** are named after the duty when the line carries a single one — for example &#x60;MFN Duty&#x60;. When the line&#39;s duty combines several duties (an MFN rate plus an additional duty such as Section 301 or Section 232), the one component holds their total and is named &#x60;Duty&#x60;. Use &#x60;/tariff-search&#x60; for the breakdown.  Fee names are passed through from the calculator. </value>
        [DataMember(Name = "name", IsRequired = true, EmitDefaultValue = true)]
        public string Name { get; set; }

        /// <summary>
        /// Ad valorem rate as a decimal fraction (&#x60;0.16&#x60; &#x3D; 16%). A decimal string, like &#x60;Money&#x60;: rates are operands in the duty and tax assessment, and binary floats cannot represent values such as &#x60;0.09975&#x60; exactly. 
        /// </summary>
        /// <value>Ad valorem rate as a decimal fraction (&#x60;0.16&#x60; &#x3D; 16%). A decimal string, like &#x60;Money&#x60;: rates are operands in the duty and tax assessment, and binary floats cannot represent values such as &#x60;0.09975&#x60; exactly. </value>
        [DataMember(Name = "rate", EmitDefaultValue = false)]
        public string Rate { get; set; }

        /// <summary>
        /// Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. 
        /// </summary>
        /// <value>Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. </value>
        [DataMember(Name = "amount", IsRequired = true, EmitDefaultValue = true)]
        public string Amount { get; set; }

        /// <summary>
        /// Gets or Sets additional properties
        /// </summary>
        [JsonExtensionData]
        public IDictionary<string, object> AdditionalProperties { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class CostComponent {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Target: ").Append(Target).Append("\n");
            sb.Append("  Name: ").Append(Name).Append("\n");
            sb.Append("  Rate: ").Append(Rate).Append("\n");
            sb.Append("  Amount: ").Append(Amount).Append("\n");
            sb.Append("  AdditionalProperties: ").Append(AdditionalProperties).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns the JSON string presentation of the object
        /// </summary>
        /// <returns>JSON string presentation of the object</returns>
        public virtual string ToJson()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this, Newtonsoft.Json.Formatting.Indented);
        }

        /// <summary>
        /// To validate all properties of the instance
        /// </summary>
        /// <param name="validationContext">Validation context</param>
        /// <returns>Validation Result</returns>
        IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        {
            if (this.Rate != null) {
                // Rate (string) pattern
                Regex regexRate = new Regex(@"^\d+(\.\d{1,6})?$", RegexOptions.CultureInvariant);
                if (!regexRate.Match(this.Rate).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for Rate, must match a pattern of " + regexRate, new [] { "Rate" });
                }
            }

            if (this.Amount != null) {
                // Amount (string) pattern
                Regex regexAmount = new Regex(@"^\d+(\.\d{1,4})?$", RegexOptions.CultureInvariant);
                if (!regexAmount.Match(this.Amount).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for Amount, must match a pattern of " + regexAmount, new [] { "Amount" });
                }
            }

            yield break;
        }
    }
}
