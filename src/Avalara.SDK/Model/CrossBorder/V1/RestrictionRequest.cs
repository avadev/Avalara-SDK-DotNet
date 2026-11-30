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
    /// RestrictionRequest
    /// </summary>
    [DataContract(Name = "RestrictionRequest")]
    public partial class RestrictionRequest : IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RestrictionRequest" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected RestrictionRequest()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="RestrictionRequest" /> class.
        /// </summary>
        /// <param name="destinationCountry">ISO 3166-1 alpha-2. (required).</param>
        /// <param name="countryOfOrigin">ISO 3166-1 alpha-2. (required).</param>
        /// <param name="shipFrom">ISO 3166-1 alpha-2..</param>
        /// <param name="hsCode">A tariff code or any leading part of one, from a 2-digit chapter upwards. Accepted on restriction checks only.  Control lists are published at whatever level the control applies to — chapter &#x60;93&#x60; covers arms, heading &#x60;3604&#x60; covers fireworks — and matching runs against the full code and then each shorter prefix of it. So a chapter or a heading is a question worth asking here, not a truncated code.  &#x60;/calculations&#x60; does not accept these: pricing needs a code that resolves to a single tariff line, and the calculator rejects anything under 6 digits. .</param>
        /// <param name="commodity">Required. &#x60;title&#x60; is mandatory; &#x60;description&#x60; is optional but strongly recommended, since several control lists are keyed on product characteristics (material, end use, technical thresholds) that an HS code alone does not express.  Always sent even when &#x60;hsCode&#x60; is present: an HS subheading can span both controlled and uncontrolled goods, so the text is what separates them.  (required).</param>
        public RestrictionRequest(string destinationCountry = default(string), string countryOfOrigin = default(string), string shipFrom = default(string), string hsCode = default(string), Commodity commodity = default(Commodity))
        {
            // to ensure "destinationCountry" is required (not null)
            if (destinationCountry == null)
            {
                throw new ArgumentNullException("destinationCountry is a required property for RestrictionRequest and cannot be null");
            }
            this.DestinationCountry = destinationCountry;
            // to ensure "countryOfOrigin" is required (not null)
            if (countryOfOrigin == null)
            {
                throw new ArgumentNullException("countryOfOrigin is a required property for RestrictionRequest and cannot be null");
            }
            this.CountryOfOrigin = countryOfOrigin;
            // to ensure "commodity" is required (not null)
            if (commodity == null)
            {
                throw new ArgumentNullException("commodity is a required property for RestrictionRequest and cannot be null");
            }
            this.Commodity = commodity;
            this.ShipFrom = shipFrom;
            this.HsCode = hsCode;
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
        [DataMember(Name = "countryOfOrigin", IsRequired = true, EmitDefaultValue = true)]
        public string CountryOfOrigin { get; set; }

        /// <summary>
        /// ISO 3166-1 alpha-2.
        /// </summary>
        /// <value>ISO 3166-1 alpha-2.</value>
        [DataMember(Name = "shipFrom", EmitDefaultValue = false)]
        public string ShipFrom { get; set; }

        /// <summary>
        /// A tariff code or any leading part of one, from a 2-digit chapter upwards. Accepted on restriction checks only.  Control lists are published at whatever level the control applies to — chapter &#x60;93&#x60; covers arms, heading &#x60;3604&#x60; covers fireworks — and matching runs against the full code and then each shorter prefix of it. So a chapter or a heading is a question worth asking here, not a truncated code.  &#x60;/calculations&#x60; does not accept these: pricing needs a code that resolves to a single tariff line, and the calculator rejects anything under 6 digits. 
        /// </summary>
        /// <value>A tariff code or any leading part of one, from a 2-digit chapter upwards. Accepted on restriction checks only.  Control lists are published at whatever level the control applies to — chapter &#x60;93&#x60; covers arms, heading &#x60;3604&#x60; covers fireworks — and matching runs against the full code and then each shorter prefix of it. So a chapter or a heading is a question worth asking here, not a truncated code.  &#x60;/calculations&#x60; does not accept these: pricing needs a code that resolves to a single tariff line, and the calculator rejects anything under 6 digits. </value>
        [DataMember(Name = "hsCode", EmitDefaultValue = false)]
        public string HsCode { get; set; }

        /// <summary>
        /// Required. &#x60;title&#x60; is mandatory; &#x60;description&#x60; is optional but strongly recommended, since several control lists are keyed on product characteristics (material, end use, technical thresholds) that an HS code alone does not express.  Always sent even when &#x60;hsCode&#x60; is present: an HS subheading can span both controlled and uncontrolled goods, so the text is what separates them. 
        /// </summary>
        /// <value>Required. &#x60;title&#x60; is mandatory; &#x60;description&#x60; is optional but strongly recommended, since several control lists are keyed on product characteristics (material, end use, technical thresholds) that an HS code alone does not express.  Always sent even when &#x60;hsCode&#x60; is present: an HS subheading can span both controlled and uncontrolled goods, so the text is what separates them. </value>
        [DataMember(Name = "commodity", IsRequired = true, EmitDefaultValue = true)]
        public Commodity Commodity { get; set; }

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
            sb.Append("class RestrictionRequest {\n");
            sb.Append("  DestinationCountry: ").Append(DestinationCountry).Append("\n");
            sb.Append("  CountryOfOrigin: ").Append(CountryOfOrigin).Append("\n");
            sb.Append("  ShipFrom: ").Append(ShipFrom).Append("\n");
            sb.Append("  HsCode: ").Append(HsCode).Append("\n");
            sb.Append("  Commodity: ").Append(Commodity).Append("\n");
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

            if (this.CountryOfOrigin != null) {
                // CountryOfOrigin (string) pattern
                Regex regexCountryOfOrigin = new Regex(@"^[A-Z]{2}$", RegexOptions.CultureInvariant);
                if (!regexCountryOfOrigin.Match(this.CountryOfOrigin).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for CountryOfOrigin, must match a pattern of " + regexCountryOfOrigin, new [] { "CountryOfOrigin" });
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

            if (this.HsCode != null) {
                // HsCode (string) pattern
                Regex regexHsCode = new Regex(@"^\d{2,20}$", RegexOptions.CultureInvariant);
                if (!regexHsCode.Match(this.HsCode).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for HsCode, must match a pattern of " + regexHsCode, new [] { "HsCode" });
                }
            }

            yield break;
        }
    }
}
