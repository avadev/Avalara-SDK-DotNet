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
    /// Restriction
    /// </summary>
    [DataContract(Name = "Restriction")]
    public partial class Restriction : IValidatableObject
    {
        /// <summary>
        /// Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;. 
        /// </summary>
        /// <value>Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum TypeEnum
        {
            /// <summary>
            /// Enum Import for value: import
            /// </summary>
            [EnumMember(Value = "import")]
            Import = 1,

            /// <summary>
            /// Enum Export for value: export
            /// </summary>
            [EnumMember(Value = "export")]
            Export = 2
        }


        /// <summary>
        /// Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;. 
        /// </summary>
        /// <value>Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;. </value>
        [DataMember(Name = "type", EmitDefaultValue = false)]
        public TypeEnum? Type { get; set; }
        /// <summary>
        /// How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it. 
        /// </summary>
        /// <value>How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it. </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum RegulationEnum
        {
            /// <summary>
            /// Enum Prohibited for value: prohibited
            /// </summary>
            [EnumMember(Value = "prohibited")]
            Prohibited = 1,

            /// <summary>
            /// Enum Restricted for value: restricted
            /// </summary>
            [EnumMember(Value = "restricted")]
            Restricted = 2
        }


        /// <summary>
        /// How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it. 
        /// </summary>
        /// <value>How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it. </value>
        [DataMember(Name = "regulation", IsRequired = true, EmitDefaultValue = true)]
        public RegulationEnum Regulation { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="Restriction" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Restriction()
        {
            this.AdditionalProperties = new Dictionary<string, object>();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Restriction" /> class.
        /// </summary>
        /// <param name="type">Direction of trade the control applies to: &#x60;import&#x60; for a control on goods entering the destination, &#x60;export&#x60; for one on goods leaving the origin. Omitted when the source does not say. Severity is not carried here — see &#x60;regulation&#x60;. .</param>
        /// <param name="regulation">How restrictive the control is; entries are ordered by it.  - &#x60;prohibited&#x60; — the goods cannot be imported on any terms; the shipment is   blocked. - &#x60;restricted&#x60; — the goods may be imported once a condition is met: a licence,   permit, certificate, documentation, labelling, a quota, or a PGA (Partner   Government Agency) requirement. &#x60;description&#x60; says which; &#x60;authority&#x60; names   the customs authority or agency that imposes it, and &#x60;reference&#x60; links to it.  (required).</param>
        /// <param name="description">description (required).</param>
        /// <param name="authority">Issuing or enforcing authority..</param>
        /// <param name="reference">Link to the authoritative source..</param>
        /// <param name="recordType">The kind of record this entry is, which decides which of the detail fields below are filled — for example a PGA determination or a UFLPA (forced-labour) risk record. Not a closed list: new values may appear. An ordinary restriction is &#x60;RESTRICTION_RULE&#x60;, or has no &#x60;recordType&#x60;; treat both the same way. .</param>
        /// <param name="pgaCode">The agency&#39;s own ACE flag code for this determination (for example &#x60;FD3&#x60;). .</param>
        /// <param name="programCode2">The agency&#39;s program code for this determination..</param>
        /// <param name="programLabel1">The agency&#39;s program name..</param>
        /// <param name="programLabel2">A secondary program name, when the agency has one..</param>
        /// <param name="pgaApplicability">Whether the agency requirement applies to this product..</param>
        /// <param name="whySelected">Why this requirement was matched to the product..</param>
        /// <param name="whatCouldChange">What could change whether the requirement applies..</param>
        /// <param name="whenApply">When the requirement applies..</param>
        /// <param name="whenDoNotApply">When the requirement does not apply..</param>
        /// <param name="questionsToAsk">Questions to answer to confirm whether the requirement applies..</param>
        /// <param name="importerAction">What the importer must do to meet the requirement..</param>
        /// <param name="pgaNotes">Additional notes on the requirement..</param>
        /// <param name="riskLevel">Risk level of the record, passed through as provided. Can appear on any &#x60;recordType&#x60;. .</param>
        /// <param name="sector">The industry sector the record applies to..</param>
        public Restriction(TypeEnum? type = default(TypeEnum?), RegulationEnum regulation = default(RegulationEnum), string description = default(string), string authority = default(string), string reference = default(string), string recordType = default(string), string pgaCode = default(string), string programCode2 = default(string), string programLabel1 = default(string), string programLabel2 = default(string), string pgaApplicability = default(string), string whySelected = default(string), string whatCouldChange = default(string), string whenApply = default(string), string whenDoNotApply = default(string), string questionsToAsk = default(string), string importerAction = default(string), string pgaNotes = default(string), string riskLevel = default(string), string sector = default(string))
        {
            this.Regulation = regulation;
            // to ensure "description" is required (not null)
            if (description == null)
            {
                throw new ArgumentNullException("description is a required property for Restriction and cannot be null");
            }
            this.Description = description;
            this.Type = type;
            this.Authority = authority;
            this.Reference = reference;
            this.RecordType = recordType;
            this.PgaCode = pgaCode;
            this.ProgramCode2 = programCode2;
            this.ProgramLabel1 = programLabel1;
            this.ProgramLabel2 = programLabel2;
            this.PgaApplicability = pgaApplicability;
            this.WhySelected = whySelected;
            this.WhatCouldChange = whatCouldChange;
            this.WhenApply = whenApply;
            this.WhenDoNotApply = whenDoNotApply;
            this.QuestionsToAsk = questionsToAsk;
            this.ImporterAction = importerAction;
            this.PgaNotes = pgaNotes;
            this.RiskLevel = riskLevel;
            this.Sector = sector;
            this.AdditionalProperties = new Dictionary<string, object>();
        }

        /// <summary>
        /// Gets or Sets Description
        /// </summary>
        [DataMember(Name = "description", IsRequired = true, EmitDefaultValue = true)]
        public string Description { get; set; }

        /// <summary>
        /// Issuing or enforcing authority.
        /// </summary>
        /// <value>Issuing or enforcing authority.</value>
        [DataMember(Name = "authority", EmitDefaultValue = false)]
        public string Authority { get; set; }

        /// <summary>
        /// Link to the authoritative source.
        /// </summary>
        /// <value>Link to the authoritative source.</value>
        [DataMember(Name = "reference", EmitDefaultValue = false)]
        public string Reference { get; set; }

        /// <summary>
        /// The kind of record this entry is, which decides which of the detail fields below are filled — for example a PGA determination or a UFLPA (forced-labour) risk record. Not a closed list: new values may appear. An ordinary restriction is &#x60;RESTRICTION_RULE&#x60;, or has no &#x60;recordType&#x60;; treat both the same way. 
        /// </summary>
        /// <value>The kind of record this entry is, which decides which of the detail fields below are filled — for example a PGA determination or a UFLPA (forced-labour) risk record. Not a closed list: new values may appear. An ordinary restriction is &#x60;RESTRICTION_RULE&#x60;, or has no &#x60;recordType&#x60;; treat both the same way. </value>
        [DataMember(Name = "recordType", EmitDefaultValue = false)]
        public string RecordType { get; set; }

        /// <summary>
        /// The agency&#39;s own ACE flag code for this determination (for example &#x60;FD3&#x60;). 
        /// </summary>
        /// <value>The agency&#39;s own ACE flag code for this determination (for example &#x60;FD3&#x60;). </value>
        [DataMember(Name = "pgaCode", EmitDefaultValue = false)]
        public string PgaCode { get; set; }

        /// <summary>
        /// The agency&#39;s program code for this determination.
        /// </summary>
        /// <value>The agency&#39;s program code for this determination.</value>
        [DataMember(Name = "programCode2", EmitDefaultValue = false)]
        public string ProgramCode2 { get; set; }

        /// <summary>
        /// The agency&#39;s program name.
        /// </summary>
        /// <value>The agency&#39;s program name.</value>
        [DataMember(Name = "programLabel1", EmitDefaultValue = false)]
        public string ProgramLabel1 { get; set; }

        /// <summary>
        /// A secondary program name, when the agency has one.
        /// </summary>
        /// <value>A secondary program name, when the agency has one.</value>
        [DataMember(Name = "programLabel2", EmitDefaultValue = false)]
        public string ProgramLabel2 { get; set; }

        /// <summary>
        /// Whether the agency requirement applies to this product.
        /// </summary>
        /// <value>Whether the agency requirement applies to this product.</value>
        [DataMember(Name = "pgaApplicability", EmitDefaultValue = false)]
        public string PgaApplicability { get; set; }

        /// <summary>
        /// Why this requirement was matched to the product.
        /// </summary>
        /// <value>Why this requirement was matched to the product.</value>
        [DataMember(Name = "whySelected", EmitDefaultValue = false)]
        public string WhySelected { get; set; }

        /// <summary>
        /// What could change whether the requirement applies.
        /// </summary>
        /// <value>What could change whether the requirement applies.</value>
        [DataMember(Name = "whatCouldChange", EmitDefaultValue = false)]
        public string WhatCouldChange { get; set; }

        /// <summary>
        /// When the requirement applies.
        /// </summary>
        /// <value>When the requirement applies.</value>
        [DataMember(Name = "whenApply", EmitDefaultValue = false)]
        public string WhenApply { get; set; }

        /// <summary>
        /// When the requirement does not apply.
        /// </summary>
        /// <value>When the requirement does not apply.</value>
        [DataMember(Name = "whenDoNotApply", EmitDefaultValue = false)]
        public string WhenDoNotApply { get; set; }

        /// <summary>
        /// Questions to answer to confirm whether the requirement applies.
        /// </summary>
        /// <value>Questions to answer to confirm whether the requirement applies.</value>
        [DataMember(Name = "questionsToAsk", EmitDefaultValue = false)]
        public string QuestionsToAsk { get; set; }

        /// <summary>
        /// What the importer must do to meet the requirement.
        /// </summary>
        /// <value>What the importer must do to meet the requirement.</value>
        [DataMember(Name = "importerAction", EmitDefaultValue = false)]
        public string ImporterAction { get; set; }

        /// <summary>
        /// Additional notes on the requirement.
        /// </summary>
        /// <value>Additional notes on the requirement.</value>
        [DataMember(Name = "pgaNotes", EmitDefaultValue = false)]
        public string PgaNotes { get; set; }

        /// <summary>
        /// Risk level of the record, passed through as provided. Can appear on any &#x60;recordType&#x60;. 
        /// </summary>
        /// <value>Risk level of the record, passed through as provided. Can appear on any &#x60;recordType&#x60;. </value>
        [DataMember(Name = "riskLevel", EmitDefaultValue = false)]
        public string RiskLevel { get; set; }

        /// <summary>
        /// The industry sector the record applies to.
        /// </summary>
        /// <value>The industry sector the record applies to.</value>
        [DataMember(Name = "sector", EmitDefaultValue = false)]
        public string Sector { get; set; }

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
            sb.Append("class Restriction {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Regulation: ").Append(Regulation).Append("\n");
            sb.Append("  Description: ").Append(Description).Append("\n");
            sb.Append("  Authority: ").Append(Authority).Append("\n");
            sb.Append("  Reference: ").Append(Reference).Append("\n");
            sb.Append("  RecordType: ").Append(RecordType).Append("\n");
            sb.Append("  PgaCode: ").Append(PgaCode).Append("\n");
            sb.Append("  ProgramCode2: ").Append(ProgramCode2).Append("\n");
            sb.Append("  ProgramLabel1: ").Append(ProgramLabel1).Append("\n");
            sb.Append("  ProgramLabel2: ").Append(ProgramLabel2).Append("\n");
            sb.Append("  PgaApplicability: ").Append(PgaApplicability).Append("\n");
            sb.Append("  WhySelected: ").Append(WhySelected).Append("\n");
            sb.Append("  WhatCouldChange: ").Append(WhatCouldChange).Append("\n");
            sb.Append("  WhenApply: ").Append(WhenApply).Append("\n");
            sb.Append("  WhenDoNotApply: ").Append(WhenDoNotApply).Append("\n");
            sb.Append("  QuestionsToAsk: ").Append(QuestionsToAsk).Append("\n");
            sb.Append("  ImporterAction: ").Append(ImporterAction).Append("\n");
            sb.Append("  PgaNotes: ").Append(PgaNotes).Append("\n");
            sb.Append("  RiskLevel: ").Append(RiskLevel).Append("\n");
            sb.Append("  Sector: ").Append(Sector).Append("\n");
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
            yield break;
        }
    }
}
