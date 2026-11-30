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
    /// One product&#39;s lane and tariff code. Every rule on these fields is applied by the compliance engine, not by schema validation here: a malformed request is a &#x60;400 invalidRequest&#x60;, an unknown country or HS code a &#x60;422 unknownCountry&#x60; / &#x60;unknownHsCode&#x60;, and a lane rule (&#x60;postal&#x60; outside the US, an unmatched &#x60;ftaName&#x60;) a &#x60;422 unsupportedRoute&#x60;. &#x60;detail&#x60; names the rule. 
    /// </summary>
    [DataContract(Name = "TariffSearchRequest")]
    public partial class TariffSearchRequest : IValidatableObject
    {
        /// <summary>
        /// Optional, with no default. &#x60;postal&#x60; (US imports only) applies US inbound postal duty treatment: punitive duties only, no CVD/ADD or FTA. &#x60;courier&#x60;, or omitting the field, applies standard duty treatment. 
        /// </summary>
        /// <value>Optional, with no default. &#x60;postal&#x60; (US imports only) applies US inbound postal duty treatment: punitive duties only, no CVD/ADD or FTA. &#x60;courier&#x60;, or omitting the field, applies standard duty treatment. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum ShipmentTypeEnum
        {
            /// <summary>
            /// Enum Postal for value: postal
            /// </summary>
            [EnumMember(Value = "postal")]
            Postal = 1,

            /// <summary>
            /// Enum Courier for value: courier
            /// </summary>
            [EnumMember(Value = "courier")]
            Courier = 2
        }


        /// <summary>
        /// Optional, with no default. &#x60;postal&#x60; (US imports only) applies US inbound postal duty treatment: punitive duties only, no CVD/ADD or FTA. &#x60;courier&#x60;, or omitting the field, applies standard duty treatment. 
        /// </summary>
        /// <value>Optional, with no default. &#x60;postal&#x60; (US imports only) applies US inbound postal duty treatment: punitive duties only, no CVD/ADD or FTA. &#x60;courier&#x60;, or omitting the field, applies standard duty treatment. </value>
        [DataMember(Name = "shipmentType", EmitDefaultValue = false)]
        public ShipmentTypeEnum? ShipmentType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="TariffSearchRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected TariffSearchRequest()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="TariffSearchRequest" /> class.
        /// </summary>
        /// <param name="shipFrom">ISO 3166-1 alpha-2 country the goods are exported from. (required).</param>
        /// <param name="destinationCountry">ISO 3166-1 alpha-2 country of import. Must be a country with a tariff schedule; &#x60;US&#x60; when &#x60;shipmentType&#x60; is &#x60;postal&#x60;.  (required).</param>
        /// <param name="countryOfOrigin">Optional. ISO 3166-1 alpha-2 country of manufacture..</param>
        /// <param name="hsCode">The destination&#39;s national tariff code, 6 to 20 digits. Separators such as dots are removed. The code must exist in the destination&#39;s schedule at the length that schedule uses (10 digits for the US): a 6-digit subheading, or a national code the destination does not have, is &#x60;422 unknownHsCode&#x60;.  (required).</param>
        /// <param name="title">Optional. The product name..</param>
        /// <param name="manufacturerName">Optional. Echoed back unchanged; it does not affect the result. CVD/ADD rates are often producer-specific, and &#x60;cvds&#x60;/&#x60;adds&#x60; list every order for the lane with its own &#x60;manufacturerName&#x60;, so pick the row for your producer, or the \&quot;ALL COMPANIES\&quot; row if none matches. .</param>
        /// <param name="shipmentType">Optional, with no default. &#x60;postal&#x60; (US imports only) applies US inbound postal duty treatment: punitive duties only, no CVD/ADD or FTA. &#x60;courier&#x60;, or omitting the field, applies standard duty treatment. .</param>
        /// <param name="preferenceProgramApplicable">Optional. When &#x60;true&#x60;, the top-level &#x60;effectiveRate&#x60; is only the selected preferential (FTA) rate: the rate for &#x60;ftaName&#x60; if given, otherwise the lowest percentage FTA rate. The full duty breakdown is still returned. Ignored for &#x60;postal&#x60;. .</param>
        /// <param name="ftaName">Optional, and read only when &#x60;preferenceProgramApplicable&#x60; is &#x60;true&#x60;. A name that matches none of the product&#39;s FTA rates is a &#x60;422 unsupportedRoute&#x60;. .</param>
        /// <param name="section232Parameters">section232Parameters.</param>
        /// <param name="exemptions">Optional. Punitive-duty exemptions claimed, each a flag named for its Chapter 99 provision. A claim only satisfies the exemption&#39;s claim requirement; whether it applies still depends on the exemption&#39;s own rules. .</param>
        /// <param name="startDate">Optional. The first effective date to search, &#x60;YYYY-MM-DD&#x60;; the first snapshot is the one in effect on this date. Defaults to today. Omit both dates for a single snapshot at today&#39;s rates. .</param>
        /// <param name="endDate">Optional. The last effective date to search, &#x60;YYYY-MM-DD&#x60;. Defaults to today. Must not be before &#x60;startDate&#x60; (&#x60;400 invalidRequest&#x60;). The response adds a snapshot for each date after &#x60;startDate&#x60;, up to this one, on which the tariff engine reports a change. .</param>
        public TariffSearchRequest(string shipFrom = default(string), string destinationCountry = default(string), string countryOfOrigin = default(string), string hsCode = default(string), string title = default(string), string manufacturerName = default(string), ShipmentTypeEnum? shipmentType = default(ShipmentTypeEnum?), bool preferenceProgramApplicable = default(bool), string ftaName = default(string), TariffSearchSection232Parameters section232Parameters = default(TariffSearchSection232Parameters), List<TariffSearchExemption> exemptions = default(List<TariffSearchExemption>), DateTime startDate = default(DateTime), DateTime endDate = default(DateTime))
        {
            // to ensure "shipFrom" is required (not null)
            if (shipFrom == null)
            {
                throw new ArgumentNullException("shipFrom is a required property for TariffSearchRequest and cannot be null");
            }
            this.ShipFrom = shipFrom;
            // to ensure "destinationCountry" is required (not null)
            if (destinationCountry == null)
            {
                throw new ArgumentNullException("destinationCountry is a required property for TariffSearchRequest and cannot be null");
            }
            this.DestinationCountry = destinationCountry;
            // to ensure "hsCode" is required (not null)
            if (hsCode == null)
            {
                throw new ArgumentNullException("hsCode is a required property for TariffSearchRequest and cannot be null");
            }
            this.HsCode = hsCode;
            this.CountryOfOrigin = countryOfOrigin;
            this.Title = title;
            this.ManufacturerName = manufacturerName;
            this.ShipmentType = shipmentType;
            this.PreferenceProgramApplicable = preferenceProgramApplicable;
            this.FtaName = ftaName;
            this.Section232Parameters = section232Parameters;
            this.Exemptions = exemptions;
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        /// <summary>
        /// ISO 3166-1 alpha-2 country the goods are exported from.
        /// </summary>
        /// <value>ISO 3166-1 alpha-2 country the goods are exported from.</value>
        [DataMember(Name = "shipFrom", IsRequired = true, EmitDefaultValue = true)]
        public string ShipFrom { get; set; }

        /// <summary>
        /// ISO 3166-1 alpha-2 country of import. Must be a country with a tariff schedule; &#x60;US&#x60; when &#x60;shipmentType&#x60; is &#x60;postal&#x60;. 
        /// </summary>
        /// <value>ISO 3166-1 alpha-2 country of import. Must be a country with a tariff schedule; &#x60;US&#x60; when &#x60;shipmentType&#x60; is &#x60;postal&#x60;. </value>
        [DataMember(Name = "destinationCountry", IsRequired = true, EmitDefaultValue = true)]
        public string DestinationCountry { get; set; }

        /// <summary>
        /// Optional. ISO 3166-1 alpha-2 country of manufacture.
        /// </summary>
        /// <value>Optional. ISO 3166-1 alpha-2 country of manufacture.</value>
        [DataMember(Name = "countryOfOrigin", EmitDefaultValue = false)]
        public string CountryOfOrigin { get; set; }

        /// <summary>
        /// The destination&#39;s national tariff code, 6 to 20 digits. Separators such as dots are removed. The code must exist in the destination&#39;s schedule at the length that schedule uses (10 digits for the US): a 6-digit subheading, or a national code the destination does not have, is &#x60;422 unknownHsCode&#x60;. 
        /// </summary>
        /// <value>The destination&#39;s national tariff code, 6 to 20 digits. Separators such as dots are removed. The code must exist in the destination&#39;s schedule at the length that schedule uses (10 digits for the US): a 6-digit subheading, or a national code the destination does not have, is &#x60;422 unknownHsCode&#x60;. </value>
        [DataMember(Name = "hsCode", IsRequired = true, EmitDefaultValue = true)]
        public string HsCode { get; set; }

        /// <summary>
        /// Optional. The product name.
        /// </summary>
        /// <value>Optional. The product name.</value>
        [DataMember(Name = "title", EmitDefaultValue = false)]
        public string Title { get; set; }

        /// <summary>
        /// Optional. Echoed back unchanged; it does not affect the result. CVD/ADD rates are often producer-specific, and &#x60;cvds&#x60;/&#x60;adds&#x60; list every order for the lane with its own &#x60;manufacturerName&#x60;, so pick the row for your producer, or the \&quot;ALL COMPANIES\&quot; row if none matches. 
        /// </summary>
        /// <value>Optional. Echoed back unchanged; it does not affect the result. CVD/ADD rates are often producer-specific, and &#x60;cvds&#x60;/&#x60;adds&#x60; list every order for the lane with its own &#x60;manufacturerName&#x60;, so pick the row for your producer, or the \&quot;ALL COMPANIES\&quot; row if none matches. </value>
        [DataMember(Name = "manufacturerName", EmitDefaultValue = false)]
        public string ManufacturerName { get; set; }

        /// <summary>
        /// Optional. When &#x60;true&#x60;, the top-level &#x60;effectiveRate&#x60; is only the selected preferential (FTA) rate: the rate for &#x60;ftaName&#x60; if given, otherwise the lowest percentage FTA rate. The full duty breakdown is still returned. Ignored for &#x60;postal&#x60;. 
        /// </summary>
        /// <value>Optional. When &#x60;true&#x60;, the top-level &#x60;effectiveRate&#x60; is only the selected preferential (FTA) rate: the rate for &#x60;ftaName&#x60; if given, otherwise the lowest percentage FTA rate. The full duty breakdown is still returned. Ignored for &#x60;postal&#x60;. </value>
        [DataMember(Name = "preferenceProgramApplicable", EmitDefaultValue = true)]
        public bool PreferenceProgramApplicable { get; set; }

        /// <summary>
        /// Optional, and read only when &#x60;preferenceProgramApplicable&#x60; is &#x60;true&#x60;. A name that matches none of the product&#39;s FTA rates is a &#x60;422 unsupportedRoute&#x60;. 
        /// </summary>
        /// <value>Optional, and read only when &#x60;preferenceProgramApplicable&#x60; is &#x60;true&#x60;. A name that matches none of the product&#39;s FTA rates is a &#x60;422 unsupportedRoute&#x60;. </value>
        [DataMember(Name = "ftaName", EmitDefaultValue = false)]
        public string FtaName { get; set; }

        /// <summary>
        /// Gets or Sets Section232Parameters
        /// </summary>
        [DataMember(Name = "section232Parameters", EmitDefaultValue = false)]
        public TariffSearchSection232Parameters Section232Parameters { get; set; }

        /// <summary>
        /// Optional. Punitive-duty exemptions claimed, each a flag named for its Chapter 99 provision. A claim only satisfies the exemption&#39;s claim requirement; whether it applies still depends on the exemption&#39;s own rules. 
        /// </summary>
        /// <value>Optional. Punitive-duty exemptions claimed, each a flag named for its Chapter 99 provision. A claim only satisfies the exemption&#39;s claim requirement; whether it applies still depends on the exemption&#39;s own rules. </value>
        [DataMember(Name = "exemptions", EmitDefaultValue = false)]
        public List<TariffSearchExemption> Exemptions { get; set; }

        /// <summary>
        /// Optional. The first effective date to search, &#x60;YYYY-MM-DD&#x60;; the first snapshot is the one in effect on this date. Defaults to today. Omit both dates for a single snapshot at today&#39;s rates. 
        /// </summary>
        /// <value>Optional. The first effective date to search, &#x60;YYYY-MM-DD&#x60;; the first snapshot is the one in effect on this date. Defaults to today. Omit both dates for a single snapshot at today&#39;s rates. </value>
        [DataMember(Name = "startDate", EmitDefaultValue = false)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Optional. The last effective date to search, &#x60;YYYY-MM-DD&#x60;. Defaults to today. Must not be before &#x60;startDate&#x60; (&#x60;400 invalidRequest&#x60;). The response adds a snapshot for each date after &#x60;startDate&#x60;, up to this one, on which the tariff engine reports a change. 
        /// </summary>
        /// <value>Optional. The last effective date to search, &#x60;YYYY-MM-DD&#x60;. Defaults to today. Must not be before &#x60;startDate&#x60; (&#x60;400 invalidRequest&#x60;). The response adds a snapshot for each date after &#x60;startDate&#x60;, up to this one, on which the tariff engine reports a change. </value>
        [DataMember(Name = "endDate", EmitDefaultValue = false)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime EndDate { get; set; }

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
            sb.Append("class TariffSearchRequest {\n");
            sb.Append("  ShipFrom: ").Append(ShipFrom).Append("\n");
            sb.Append("  DestinationCountry: ").Append(DestinationCountry).Append("\n");
            sb.Append("  CountryOfOrigin: ").Append(CountryOfOrigin).Append("\n");
            sb.Append("  HsCode: ").Append(HsCode).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  ManufacturerName: ").Append(ManufacturerName).Append("\n");
            sb.Append("  ShipmentType: ").Append(ShipmentType).Append("\n");
            sb.Append("  PreferenceProgramApplicable: ").Append(PreferenceProgramApplicable).Append("\n");
            sb.Append("  FtaName: ").Append(FtaName).Append("\n");
            sb.Append("  Section232Parameters: ").Append(Section232Parameters).Append("\n");
            sb.Append("  Exemptions: ").Append(Exemptions).Append("\n");
            sb.Append("  StartDate: ").Append(StartDate).Append("\n");
            sb.Append("  EndDate: ").Append(EndDate).Append("\n");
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
            // Title (string) maxLength
            if (this.Title != null && this.Title.Length > 1000)
            {
                yield return new ValidationResult("Invalid value for Title, length must be less than 1000.", new [] { "Title" });
            }

            // ManufacturerName (string) maxLength
            if (this.ManufacturerName != null && this.ManufacturerName.Length > 1000)
            {
                yield return new ValidationResult("Invalid value for ManufacturerName, length must be less than 1000.", new [] { "ManufacturerName" });
            }

            // FtaName (string) maxLength
            if (this.FtaName != null && this.FtaName.Length > 200)
            {
                yield return new ValidationResult("Invalid value for FtaName, length must be less than 200.", new [] { "FtaName" });
            }

            yield break;
        }
    }
}
