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
    /// CalculationRequest
    /// </summary>
    [DataContract(Name = "CalculationRequest")]
    public partial class CalculationRequest : IValidatableObject
    {

        /// <summary>
        /// State or province of the destination. **Applies to &#x60;US&#x60; and &#x60;CA&#x60; only** — do not supply it for any other destination country: there any non-blank value is rejected with &#x60;400 invalidRequest&#x60;, and a blank one is ignored. For &#x60;US&#x60; and &#x60;CA&#x60; it must be one of that country&#39;s &#x60;RegionCode&#x60; values, matched case-insensitively; anything else — including a country-prefixed &#x60;CA-ON&#x60; — is rejected with &#x60;400 invalidDestinationRegion&#x60;, and a blank value counts as omitted.  | &#x60;destinationCountry&#x60; | &#x60;destinationRegion&#x60; | |- --|- --| | &#x60;CA&#x60; | **Required.** Provincial tax (GST/HST/QST) cannot be resolved without it. | | &#x60;US&#x60; | **Required.** State sales tax cannot be resolved without it. | | anything else | Must not be supplied. |  Required for both, so no US or CA calculation can silently omit sub-national tax: omitting it is rejected with &#x60;400 destinationRegionRequired&#x60; rather than returning an under-assessed total.  The US/CA requirement is enforced server-side. The schema expresses it with an &#x60;if&#x60;/&#x60;then&#x60; conditional, which some code generators silently drop — do not rely on generated clients to enforce it. 
        /// </summary>
        /// <value>State or province of the destination. **Applies to &#x60;US&#x60; and &#x60;CA&#x60; only** — do not supply it for any other destination country: there any non-blank value is rejected with &#x60;400 invalidRequest&#x60;, and a blank one is ignored. For &#x60;US&#x60; and &#x60;CA&#x60; it must be one of that country&#39;s &#x60;RegionCode&#x60; values, matched case-insensitively; anything else — including a country-prefixed &#x60;CA-ON&#x60; — is rejected with &#x60;400 invalidDestinationRegion&#x60;, and a blank value counts as omitted.  | &#x60;destinationCountry&#x60; | &#x60;destinationRegion&#x60; | |- --|- --| | &#x60;CA&#x60; | **Required.** Provincial tax (GST/HST/QST) cannot be resolved without it. | | &#x60;US&#x60; | **Required.** State sales tax cannot be resolved without it. | | anything else | Must not be supplied. |  Required for both, so no US or CA calculation can silently omit sub-national tax: omitting it is rejected with &#x60;400 destinationRegionRequired&#x60; rather than returning an under-assessed total.  The US/CA requirement is enforced server-side. The schema expresses it with an &#x60;if&#x60;/&#x60;then&#x60; conditional, which some code generators silently drop — do not rely on generated clients to enforce it. </value>
        [DataMember(Name = "destinationRegion", EmitDefaultValue = false)]
        public RegionCode? DestinationRegion { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="CalculationRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected CalculationRequest()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="CalculationRequest" /> class.
        /// </summary>
        /// <param name="destinationCountry">ISO 3166-1 alpha-2. (required).</param>
        /// <param name="destinationRegion">State or province of the destination. **Applies to &#x60;US&#x60; and &#x60;CA&#x60; only** — do not supply it for any other destination country: there any non-blank value is rejected with &#x60;400 invalidRequest&#x60;, and a blank one is ignored. For &#x60;US&#x60; and &#x60;CA&#x60; it must be one of that country&#39;s &#x60;RegionCode&#x60; values, matched case-insensitively; anything else — including a country-prefixed &#x60;CA-ON&#x60; — is rejected with &#x60;400 invalidDestinationRegion&#x60;, and a blank value counts as omitted.  | &#x60;destinationCountry&#x60; | &#x60;destinationRegion&#x60; | |- --|- --| | &#x60;CA&#x60; | **Required.** Provincial tax (GST/HST/QST) cannot be resolved without it. | | &#x60;US&#x60; | **Required.** State sales tax cannot be resolved without it. | | anything else | Must not be supplied. |  Required for both, so no US or CA calculation can silently omit sub-national tax: omitting it is rejected with &#x60;400 destinationRegionRequired&#x60; rather than returning an under-assessed total.  The US/CA requirement is enforced server-side. The schema expresses it with an &#x60;if&#x60;/&#x60;then&#x60; conditional, which some code generators silently drop — do not rely on generated clients to enforce it. .</param>
        /// <param name="shipFrom">ISO 3166-1 alpha-2. (required).</param>
        /// <param name="currency">ISO 4217. Defaults to &#x60;USD&#x60; when omitted. (required) (default to &quot;USD&quot;).</param>
        /// <param name="shippingCost">Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. .</param>
        /// <param name="handlingCost">Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. .</param>
        /// <param name="insuranceCost">Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. .</param>
        /// <param name="natureType">Optional UPU nature type of the whole shipment (code list CL136). &#x60;31&#x60; (gift) applies the destination&#39;s gift relief, and the response&#39;s &#x60;additionalInfo&#x60; gives the reason. Any other value, or none, gives the standard calculation.  Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift: gift relief is only for goods sent without payment. A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax. .</param>
        /// <param name="items">A request is capped at 30 items.  Splitting a shipment across several calls does **not** produce the same result as one call: &#x60;shippingCost&#x60;, &#x60;handlingCost&#x60;, and &#x60;insuranceCost&#x60; are allocated pro-rata across the items *in that request*, so splitting changes every tax base and therefore the tax. If you must split a larger shipment, apportion the shipment-level costs across the calls yourself, in proportion to each call&#39;s goods value. Thresholds based on the shipment total, such as de minimis, can still give a different result.  (required).</param>
        public CalculationRequest(string destinationCountry = default(string), RegionCode? destinationRegion = default(RegionCode?), string shipFrom = default(string), string currency = @"USD", string shippingCost = default(string), string handlingCost = default(string), string insuranceCost = default(string), string natureType = default(string), List<CalculationRequestItem> items = default(List<CalculationRequestItem>))
        {
            // to ensure "destinationCountry" is required (not null)
            if (destinationCountry == null)
            {
                throw new ArgumentNullException("destinationCountry is a required property for CalculationRequest and cannot be null");
            }
            this.DestinationCountry = destinationCountry;
            // to ensure "shipFrom" is required (not null)
            if (shipFrom == null)
            {
                throw new ArgumentNullException("shipFrom is a required property for CalculationRequest and cannot be null");
            }
            this.ShipFrom = shipFrom;
            // to ensure "currency" is required (not null)
            if (currency == null)
            {
                throw new ArgumentNullException("currency is a required property for CalculationRequest and cannot be null");
            }
            this.Currency = currency;
            // to ensure "items" is required (not null)
            if (items == null)
            {
                throw new ArgumentNullException("items is a required property for CalculationRequest and cannot be null");
            }
            this.Items = items;
            this.DestinationRegion = destinationRegion;
            this.ShippingCost = shippingCost;
            this.HandlingCost = handlingCost;
            this.InsuranceCost = insuranceCost;
            this.NatureType = natureType;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        /// <summary>
        /// ISO 3166-1 alpha-2.
        /// </summary>
        /// <value>ISO 3166-1 alpha-2.</value>
        [DataMember(Name = "destinationCountry", IsRequired = true, EmitDefaultValue = true)]
        public string DestinationCountry { get; set; }

        /// <summary>
        /// ISO 3166-1 alpha-2.
        /// </summary>
        /// <value>ISO 3166-1 alpha-2.</value>
        [DataMember(Name = "shipFrom", IsRequired = true, EmitDefaultValue = true)]
        public string ShipFrom { get; set; }

        /// <summary>
        /// ISO 4217. Defaults to &#x60;USD&#x60; when omitted.
        /// </summary>
        /// <value>ISO 4217. Defaults to &#x60;USD&#x60; when omitted.</value>
        [DataMember(Name = "currency", IsRequired = true, EmitDefaultValue = true)]
        public string Currency { get; set; }

        /// <summary>
        /// Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. 
        /// </summary>
        /// <value>Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. </value>
        [DataMember(Name = "shippingCost", EmitDefaultValue = false)]
        public string ShippingCost { get; set; }

        /// <summary>
        /// Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. 
        /// </summary>
        /// <value>Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. </value>
        [DataMember(Name = "handlingCost", EmitDefaultValue = false)]
        public string HandlingCost { get; set; }

        /// <summary>
        /// Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. 
        /// </summary>
        /// <value>Non-negative decimal string, up to 4 decimal places.  Never a JSON number — &#x60;20.00&#x60; parses to &#x60;20&#x60;, losing scale, and float arithmetic breaks reconciliation against a broker&#39;s figures.  Negative values are rejected. No monetary field in this API is signed: declared values and shipment costs cannot be negative, and duty relief or preferential treatment is expressed as a lower rate rather than a negative cost component. </value>
        [DataMember(Name = "insuranceCost", EmitDefaultValue = false)]
        public string InsuranceCost { get; set; }

        /// <summary>
        /// Optional UPU nature type of the whole shipment (code list CL136). &#x60;31&#x60; (gift) applies the destination&#39;s gift relief, and the response&#39;s &#x60;additionalInfo&#x60; gives the reason. Any other value, or none, gives the standard calculation.  Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift: gift relief is only for goods sent without payment. A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax. 
        /// </summary>
        /// <value>Optional UPU nature type of the whole shipment (code list CL136). &#x60;31&#x60; (gift) applies the destination&#39;s gift relief, and the response&#39;s &#x60;additionalInfo&#x60; gives the reason. Any other value, or none, gives the standard calculation.  Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift: gift relief is only for goods sent without payment. A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax. </value>
        /// <example>31</example>
        [DataMember(Name = "natureType", EmitDefaultValue = false)]
        public string NatureType { get; set; }

        /// <summary>
        /// A request is capped at 30 items.  Splitting a shipment across several calls does **not** produce the same result as one call: &#x60;shippingCost&#x60;, &#x60;handlingCost&#x60;, and &#x60;insuranceCost&#x60; are allocated pro-rata across the items *in that request*, so splitting changes every tax base and therefore the tax. If you must split a larger shipment, apportion the shipment-level costs across the calls yourself, in proportion to each call&#39;s goods value. Thresholds based on the shipment total, such as de minimis, can still give a different result. 
        /// </summary>
        /// <value>A request is capped at 30 items.  Splitting a shipment across several calls does **not** produce the same result as one call: &#x60;shippingCost&#x60;, &#x60;handlingCost&#x60;, and &#x60;insuranceCost&#x60; are allocated pro-rata across the items *in that request*, so splitting changes every tax base and therefore the tax. If you must split a larger shipment, apportion the shipment-level costs across the calls yourself, in proportion to each call&#39;s goods value. Thresholds based on the shipment total, such as de minimis, can still give a different result. </value>
        [DataMember(Name = "items", IsRequired = true, EmitDefaultValue = true)]
        public List<CalculationRequestItem> Items { get; set; }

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
            sb.Append("class CalculationRequest {\n");
            sb.Append("  DestinationCountry: ").Append(DestinationCountry).Append("\n");
            sb.Append("  DestinationRegion: ").Append(DestinationRegion).Append("\n");
            sb.Append("  ShipFrom: ").Append(ShipFrom).Append("\n");
            sb.Append("  Currency: ").Append(Currency).Append("\n");
            sb.Append("  ShippingCost: ").Append(ShippingCost).Append("\n");
            sb.Append("  HandlingCost: ").Append(HandlingCost).Append("\n");
            sb.Append("  InsuranceCost: ").Append(InsuranceCost).Append("\n");
            sb.Append("  NatureType: ").Append(NatureType).Append("\n");
            sb.Append("  Items: ").Append(Items).Append("\n");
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
            if (this.DestinationCountry != null) {
                // DestinationCountry (string) pattern
                Regex regexDestinationCountry = new Regex(@"^[A-Z]{2}$", RegexOptions.CultureInvariant);
                if (!regexDestinationCountry.Match(this.DestinationCountry).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for DestinationCountry, must match a pattern of " + regexDestinationCountry, new [] { "DestinationCountry" });
                }
            }

            if (this.ShipFrom != null) {
                // ShipFrom (string) pattern
                Regex regexShipFrom = new Regex(@"^[A-Z]{2}$", RegexOptions.CultureInvariant);
                if (!regexShipFrom.Match(this.ShipFrom).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for ShipFrom, must match a pattern of " + regexShipFrom, new [] { "ShipFrom" });
                }
            }

            if (this.Currency != null) {
                // Currency (string) pattern
                Regex regexCurrency = new Regex(@"^[A-Z]{3}$", RegexOptions.CultureInvariant);
                if (!regexCurrency.Match(this.Currency).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for Currency, must match a pattern of " + regexCurrency, new [] { "Currency" });
                }
            }

            if (this.ShippingCost != null) {
                // ShippingCost (string) pattern
                Regex regexShippingCost = new Regex(@"^\d+(\.\d{1,4})?$", RegexOptions.CultureInvariant);
                if (!regexShippingCost.Match(this.ShippingCost).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for ShippingCost, must match a pattern of " + regexShippingCost, new [] { "ShippingCost" });
                }
            }

            if (this.HandlingCost != null) {
                // HandlingCost (string) pattern
                Regex regexHandlingCost = new Regex(@"^\d+(\.\d{1,4})?$", RegexOptions.CultureInvariant);
                if (!regexHandlingCost.Match(this.HandlingCost).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for HandlingCost, must match a pattern of " + regexHandlingCost, new [] { "HandlingCost" });
                }
            }

            if (this.InsuranceCost != null) {
                // InsuranceCost (string) pattern
                Regex regexInsuranceCost = new Regex(@"^\d+(\.\d{1,4})?$", RegexOptions.CultureInvariant);
                if (!regexInsuranceCost.Match(this.InsuranceCost).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for InsuranceCost, must match a pattern of " + regexInsuranceCost, new [] { "InsuranceCost" });
                }
            }

            // NatureType (string) maxLength
            if (this.NatureType != null && this.NatureType.Length > 32)
            {
                yield return new ValidationResult("Invalid value for NatureType, length must be less than 32.", new [] { "NatureType" });
            }

            yield break;
        }
    }
}
