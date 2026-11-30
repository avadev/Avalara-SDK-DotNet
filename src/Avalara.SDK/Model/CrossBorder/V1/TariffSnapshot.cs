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
    /// One dated tariff snapshot for the product, returned whole; the response is an array of these in date order, starting at the window&#39;s first date. The request fields are echoed; everything else is as of &#x60;effectiveDate&#x60;.  &#x60;cvds&#x60; and &#x60;adds&#x60; are present only when &#x60;hasCVD&#x60; and &#x60;hasADD&#x60; are &#x60;true&#x60;. 
    /// </summary>
    [DataContract(Name = "TariffSnapshot")]
    public partial class TariffSnapshot : IValidatableObject
    {
        /// <summary>
        /// Defines ShipmentType
        /// </summary>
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
        /// Gets or Sets ShipmentType
        /// </summary>
        [DataMember(Name = "shipmentType", EmitDefaultValue = false)]
        public ShipmentTypeEnum? ShipmentType { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="TariffSnapshot" /> class.
        /// </summary>
        /// <param name="shipFrom">shipFrom.</param>
        /// <param name="destinationCountry">destinationCountry.</param>
        /// <param name="countryOfOrigin">countryOfOrigin.</param>
        /// <param name="hsCode">The code the snapshot was computed for, with any separators removed..</param>
        /// <param name="title">title.</param>
        /// <param name="manufacturerName">manufacturerName.</param>
        /// <param name="shipmentType">shipmentType.</param>
        /// <param name="effectiveDate">The effective date this snapshot describes..</param>
        /// <param name="effectiveRate">Total ad valorem duty as a decimal-fraction string (&#x60;\&quot;0.15\&quot;&#x60; is 15%): MFN, punitive and, where they apply, CVD/ADD. With &#x60;preferenceProgramApplicable&#x60;, it is only the selected FTA rate. With &#x60;postal&#x60;, it is only the punitive rates. Absent when a per-unit duty applies, since no single percentage then describes the duty. .</param>
        /// <param name="effectiveRateFormula">How &#x60;effectiveRate&#x60; was assembled from the components below..</param>
        /// <param name="duty">duty.</param>
        /// <param name="hasRestrictions">hasRestrictions.</param>
        /// <param name="hasPGA">Whether a partner government agency requirement applies at the destination..</param>
        /// <param name="restrictions">restrictions.</param>
        /// <param name="hasCVD">hasCVD.</param>
        /// <param name="cvds">Countervailing duty orders that cover the product..</param>
        /// <param name="hasADD">hasADD.</param>
        /// <param name="adds">Anti-dumping duty orders that cover the product..</param>
        public TariffSnapshot(string shipFrom = default(string), string destinationCountry = default(string), string countryOfOrigin = default(string), string hsCode = default(string), string title = default(string), string manufacturerName = default(string), ShipmentTypeEnum? shipmentType = default(ShipmentTypeEnum?), DateTime effectiveDate = default(DateTime), string effectiveRate = default(string), string effectiveRateFormula = default(string), TariffSearchDuty duty = default(TariffSearchDuty), bool hasRestrictions = default(bool), bool hasPGA = default(bool), List<TariffSearchRestriction> restrictions = default(List<TariffSearchRestriction>), bool hasCVD = default(bool), List<TariffSearchCvdAdd> cvds = default(List<TariffSearchCvdAdd>), bool hasADD = default(bool), List<TariffSearchCvdAdd> adds = default(List<TariffSearchCvdAdd>))
        {
            this.ShipFrom = shipFrom;
            this.DestinationCountry = destinationCountry;
            this.CountryOfOrigin = countryOfOrigin;
            this.HsCode = hsCode;
            this.Title = title;
            this.ManufacturerName = manufacturerName;
            this.ShipmentType = shipmentType;
            this.EffectiveDate = effectiveDate;
            this.EffectiveRate = effectiveRate;
            this.EffectiveRateFormula = effectiveRateFormula;
            this.Duty = duty;
            this.HasRestrictions = hasRestrictions;
            this.HasPGA = hasPGA;
            this.Restrictions = restrictions;
            this.HasCVD = hasCVD;
            this.Cvds = cvds;
            this.HasADD = hasADD;
            this.Adds = adds;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        /// <summary>
        /// Gets or Sets ShipFrom
        /// </summary>
        [DataMember(Name = "shipFrom", EmitDefaultValue = false)]
        public string ShipFrom { get; set; }

        /// <summary>
        /// Gets or Sets DestinationCountry
        /// </summary>
        [DataMember(Name = "destinationCountry", EmitDefaultValue = false)]
        public string DestinationCountry { get; set; }

        /// <summary>
        /// Gets or Sets CountryOfOrigin
        /// </summary>
        [DataMember(Name = "countryOfOrigin", EmitDefaultValue = false)]
        public string CountryOfOrigin { get; set; }

        /// <summary>
        /// The code the snapshot was computed for, with any separators removed.
        /// </summary>
        /// <value>The code the snapshot was computed for, with any separators removed.</value>
        [DataMember(Name = "hsCode", EmitDefaultValue = false)]
        public string HsCode { get; set; }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        [DataMember(Name = "title", EmitDefaultValue = false)]
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets ManufacturerName
        /// </summary>
        [DataMember(Name = "manufacturerName", EmitDefaultValue = false)]
        public string ManufacturerName { get; set; }

        /// <summary>
        /// The effective date this snapshot describes.
        /// </summary>
        /// <value>The effective date this snapshot describes.</value>
        [DataMember(Name = "effectiveDate", EmitDefaultValue = false)]
        [JsonConverter(typeof(OpenAPIDateConverter))]
        public DateTime EffectiveDate { get; set; }

        /// <summary>
        /// Total ad valorem duty as a decimal-fraction string (&#x60;\&quot;0.15\&quot;&#x60; is 15%): MFN, punitive and, where they apply, CVD/ADD. With &#x60;preferenceProgramApplicable&#x60;, it is only the selected FTA rate. With &#x60;postal&#x60;, it is only the punitive rates. Absent when a per-unit duty applies, since no single percentage then describes the duty. 
        /// </summary>
        /// <value>Total ad valorem duty as a decimal-fraction string (&#x60;\&quot;0.15\&quot;&#x60; is 15%): MFN, punitive and, where they apply, CVD/ADD. With &#x60;preferenceProgramApplicable&#x60;, it is only the selected FTA rate. With &#x60;postal&#x60;, it is only the punitive rates. Absent when a per-unit duty applies, since no single percentage then describes the duty. </value>
        [DataMember(Name = "effectiveRate", EmitDefaultValue = false)]
        public string EffectiveRate { get; set; }

        /// <summary>
        /// How &#x60;effectiveRate&#x60; was assembled from the components below.
        /// </summary>
        /// <value>How &#x60;effectiveRate&#x60; was assembled from the components below.</value>
        [DataMember(Name = "effectiveRateFormula", EmitDefaultValue = false)]
        public string EffectiveRateFormula { get; set; }

        /// <summary>
        /// Gets or Sets Duty
        /// </summary>
        [DataMember(Name = "duty", EmitDefaultValue = false)]
        public TariffSearchDuty Duty { get; set; }

        /// <summary>
        /// Gets or Sets HasRestrictions
        /// </summary>
        [DataMember(Name = "hasRestrictions", EmitDefaultValue = true)]
        public bool HasRestrictions { get; set; }

        /// <summary>
        /// Whether a partner government agency requirement applies at the destination.
        /// </summary>
        /// <value>Whether a partner government agency requirement applies at the destination.</value>
        [DataMember(Name = "hasPGA", EmitDefaultValue = true)]
        public bool HasPGA { get; set; }

        /// <summary>
        /// Gets or Sets Restrictions
        /// </summary>
        [DataMember(Name = "restrictions", EmitDefaultValue = false)]
        public List<TariffSearchRestriction> Restrictions { get; set; }

        /// <summary>
        /// Gets or Sets HasCVD
        /// </summary>
        [DataMember(Name = "hasCVD", EmitDefaultValue = true)]
        public bool HasCVD { get; set; }

        /// <summary>
        /// Countervailing duty orders that cover the product.
        /// </summary>
        /// <value>Countervailing duty orders that cover the product.</value>
        [DataMember(Name = "cvds", EmitDefaultValue = false)]
        public List<TariffSearchCvdAdd> Cvds { get; set; }

        /// <summary>
        /// Gets or Sets HasADD
        /// </summary>
        [DataMember(Name = "hasADD", EmitDefaultValue = true)]
        public bool HasADD { get; set; }

        /// <summary>
        /// Anti-dumping duty orders that cover the product.
        /// </summary>
        /// <value>Anti-dumping duty orders that cover the product.</value>
        [DataMember(Name = "adds", EmitDefaultValue = false)]
        public List<TariffSearchCvdAdd> Adds { get; set; }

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
            sb.Append("class TariffSnapshot {\n");
            sb.Append("  ShipFrom: ").Append(ShipFrom).Append("\n");
            sb.Append("  DestinationCountry: ").Append(DestinationCountry).Append("\n");
            sb.Append("  CountryOfOrigin: ").Append(CountryOfOrigin).Append("\n");
            sb.Append("  HsCode: ").Append(HsCode).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  ManufacturerName: ").Append(ManufacturerName).Append("\n");
            sb.Append("  ShipmentType: ").Append(ShipmentType).Append("\n");
            sb.Append("  EffectiveDate: ").Append(EffectiveDate).Append("\n");
            sb.Append("  EffectiveRate: ").Append(EffectiveRate).Append("\n");
            sb.Append("  EffectiveRateFormula: ").Append(EffectiveRateFormula).Append("\n");
            sb.Append("  Duty: ").Append(Duty).Append("\n");
            sb.Append("  HasRestrictions: ").Append(HasRestrictions).Append("\n");
            sb.Append("  HasPGA: ").Append(HasPGA).Append("\n");
            sb.Append("  Restrictions: ").Append(Restrictions).Append("\n");
            sb.Append("  HasCVD: ").Append(HasCVD).Append("\n");
            sb.Append("  Cvds: ").Append(Cvds).Append("\n");
            sb.Append("  HasADD: ").Append(HasADD).Append("\n");
            sb.Append("  Adds: ").Append(Adds).Append("\n");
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
            if (this.EffectiveRate != null) {
                // EffectiveRate (string) pattern
                Regex regexEffectiveRate = new Regex(@"^-?\d+(\.\d+)?$", RegexOptions.CultureInvariant);
                if (!regexEffectiveRate.Match(this.EffectiveRate).Success)
                {
                    yield return new System.ComponentModel.DataAnnotations.ValidationResult("Invalid value for EffectiveRate, must match a pattern of " + regexEffectiveRate, new [] { "EffectiveRate" });
                }
            }

            yield break;
        }
    }
}
