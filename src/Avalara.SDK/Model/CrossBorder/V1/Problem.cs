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
    /// RFC 9457 problem details, returned by every endpoint on every error status.
    /// </summary>
    [DataContract(Name = "Problem")]
    public partial class Problem : IValidatableObject
    {
        /// <summary>
        /// Stable, machine-readable, and safe to branch on. New codes may be added over time, so handle an unrecognised &#x60;code&#x60; by its HTTP &#x60;status&#x60;.  | Code | Status | Number | Meaning | |- --|- --|- --|- --| | &#x60;invalidRequest&#x60; | 400 | 3070 | Malformed JSON, a schema violation, or a non-blank &#x60;destinationRegion&#x60; for a destination other than &#x60;US&#x60;/&#x60;CA&#x60; | | &#x60;missingCommodity&#x60; | 400 | 3005 | &#x60;commodity&#x60; or &#x60;commodity.title&#x60; absent | | &#x60;missingParty&#x60; | 400 | 3005 | No party supplied, or a party missing &#x60;name&#x60;/&#x60;partyType&#x60; | | &#x60;destinationRegionRequired&#x60; | 400 | 3005 | Absent or blank for a &#x60;US&#x60; or &#x60;CA&#x60; destination | | &#x60;invalidDestinationRegion&#x60; | 400 | 3070 | For a &#x60;US&#x60; or &#x60;CA&#x60; destination, a region that is not one of that country&#39;s codes (&#x60;NY&#x60; with &#x60;CA&#x60;, &#x60;CA-ON&#x60;) | | &#x60;unauthorized&#x60; | 401 | 3034 | Missing, expired, or invalid credentials | | &#x60;forbidden&#x60; | 403 | 3031 | Credentials valid but the account is not authorized for this operation | | &#x60;notFound&#x60; | 404 | 3070 | No endpoint is published at the path | | &#x60;methodNotAllowed&#x60; | 405 | 3070 | The path does not offer the method; &#x60;Allow&#x60; lists what it does | | &#x60;notAcceptable&#x60; | 406 | 3070 | &#x60;Accept&#x60; does not allow &#x60;application/json&#x60; | | &#x60;unsupportedMediaType&#x60; | 415 | 3070 | &#x60;Content-Type&#x60; is not &#x60;application/json&#x60; | | &#x60;insufficientDetail&#x60; | 422 | 3106 | Input understood but too thin to produce a result | | &#x60;unknownCountry&#x60; | 422 | 3107 | Destination country not supported — the same code on every endpoint | | &#x60;unknownHsCode&#x60; | 422 | 3102 | Code absent from the destination schedule | | &#x60;unsupportedRoute&#x60; | 422 | 3104 | The source cannot answer for this trade lane or code | | &#x60;unclassifiableCommodity&#x60; | 422 | 3106 | The classifier declined to place the product — &#x60;mode: enhanced&#x60; on &#x60;/hs-classifications&#x60;, or a &#x60;/calculations&#x60; line without &#x60;hsCode&#x60;. Never returned for &#x60;mode: fast&#x60; | | &#x60;rateLimited&#x60; | 429 | 3004 | Quota exceeded | | &#x60;internalError&#x60; | 500 | 3050 | Unexpected server-side failure | | &#x60;sourceUnavailable&#x60; | 503 | 3209 | A required data source was temporarily unavailable | 
        /// </summary>
        /// <value>Stable, machine-readable, and safe to branch on. New codes may be added over time, so handle an unrecognised &#x60;code&#x60; by its HTTP &#x60;status&#x60;.  | Code | Status | Number | Meaning | |- --|- --|- --|- --| | &#x60;invalidRequest&#x60; | 400 | 3070 | Malformed JSON, a schema violation, or a non-blank &#x60;destinationRegion&#x60; for a destination other than &#x60;US&#x60;/&#x60;CA&#x60; | | &#x60;missingCommodity&#x60; | 400 | 3005 | &#x60;commodity&#x60; or &#x60;commodity.title&#x60; absent | | &#x60;missingParty&#x60; | 400 | 3005 | No party supplied, or a party missing &#x60;name&#x60;/&#x60;partyType&#x60; | | &#x60;destinationRegionRequired&#x60; | 400 | 3005 | Absent or blank for a &#x60;US&#x60; or &#x60;CA&#x60; destination | | &#x60;invalidDestinationRegion&#x60; | 400 | 3070 | For a &#x60;US&#x60; or &#x60;CA&#x60; destination, a region that is not one of that country&#39;s codes (&#x60;NY&#x60; with &#x60;CA&#x60;, &#x60;CA-ON&#x60;) | | &#x60;unauthorized&#x60; | 401 | 3034 | Missing, expired, or invalid credentials | | &#x60;forbidden&#x60; | 403 | 3031 | Credentials valid but the account is not authorized for this operation | | &#x60;notFound&#x60; | 404 | 3070 | No endpoint is published at the path | | &#x60;methodNotAllowed&#x60; | 405 | 3070 | The path does not offer the method; &#x60;Allow&#x60; lists what it does | | &#x60;notAcceptable&#x60; | 406 | 3070 | &#x60;Accept&#x60; does not allow &#x60;application/json&#x60; | | &#x60;unsupportedMediaType&#x60; | 415 | 3070 | &#x60;Content-Type&#x60; is not &#x60;application/json&#x60; | | &#x60;insufficientDetail&#x60; | 422 | 3106 | Input understood but too thin to produce a result | | &#x60;unknownCountry&#x60; | 422 | 3107 | Destination country not supported — the same code on every endpoint | | &#x60;unknownHsCode&#x60; | 422 | 3102 | Code absent from the destination schedule | | &#x60;unsupportedRoute&#x60; | 422 | 3104 | The source cannot answer for this trade lane or code | | &#x60;unclassifiableCommodity&#x60; | 422 | 3106 | The classifier declined to place the product — &#x60;mode: enhanced&#x60; on &#x60;/hs-classifications&#x60;, or a &#x60;/calculations&#x60; line without &#x60;hsCode&#x60;. Never returned for &#x60;mode: fast&#x60; | | &#x60;rateLimited&#x60; | 429 | 3004 | Quota exceeded | | &#x60;internalError&#x60; | 500 | 3050 | Unexpected server-side failure | | &#x60;sourceUnavailable&#x60; | 503 | 3209 | A required data source was temporarily unavailable | </value>
        [JsonConverter(typeof(StringEnumConverter))]
        public enum CodeEnum
        {
            /// <summary>
            /// Enum InvalidRequest for value: invalidRequest
            /// </summary>
            [EnumMember(Value = "invalidRequest")]
            InvalidRequest = 1,

            /// <summary>
            /// Enum MissingCommodity for value: missingCommodity
            /// </summary>
            [EnumMember(Value = "missingCommodity")]
            MissingCommodity = 2,

            /// <summary>
            /// Enum MissingParty for value: missingParty
            /// </summary>
            [EnumMember(Value = "missingParty")]
            MissingParty = 3,

            /// <summary>
            /// Enum DestinationRegionRequired for value: destinationRegionRequired
            /// </summary>
            [EnumMember(Value = "destinationRegionRequired")]
            DestinationRegionRequired = 4,

            /// <summary>
            /// Enum InvalidDestinationRegion for value: invalidDestinationRegion
            /// </summary>
            [EnumMember(Value = "invalidDestinationRegion")]
            InvalidDestinationRegion = 5,

            /// <summary>
            /// Enum Unauthorized for value: unauthorized
            /// </summary>
            [EnumMember(Value = "unauthorized")]
            Unauthorized = 6,

            /// <summary>
            /// Enum Forbidden for value: forbidden
            /// </summary>
            [EnumMember(Value = "forbidden")]
            Forbidden = 7,

            /// <summary>
            /// Enum NotFound for value: notFound
            /// </summary>
            [EnumMember(Value = "notFound")]
            NotFound = 8,

            /// <summary>
            /// Enum MethodNotAllowed for value: methodNotAllowed
            /// </summary>
            [EnumMember(Value = "methodNotAllowed")]
            MethodNotAllowed = 9,

            /// <summary>
            /// Enum NotAcceptable for value: notAcceptable
            /// </summary>
            [EnumMember(Value = "notAcceptable")]
            NotAcceptable = 10,

            /// <summary>
            /// Enum UnsupportedMediaType for value: unsupportedMediaType
            /// </summary>
            [EnumMember(Value = "unsupportedMediaType")]
            UnsupportedMediaType = 11,

            /// <summary>
            /// Enum InsufficientDetail for value: insufficientDetail
            /// </summary>
            [EnumMember(Value = "insufficientDetail")]
            InsufficientDetail = 12,

            /// <summary>
            /// Enum UnknownCountry for value: unknownCountry
            /// </summary>
            [EnumMember(Value = "unknownCountry")]
            UnknownCountry = 13,

            /// <summary>
            /// Enum UnknownHsCode for value: unknownHsCode
            /// </summary>
            [EnumMember(Value = "unknownHsCode")]
            UnknownHsCode = 14,

            /// <summary>
            /// Enum UnsupportedRoute for value: unsupportedRoute
            /// </summary>
            [EnumMember(Value = "unsupportedRoute")]
            UnsupportedRoute = 15,

            /// <summary>
            /// Enum UnclassifiableCommodity for value: unclassifiableCommodity
            /// </summary>
            [EnumMember(Value = "unclassifiableCommodity")]
            UnclassifiableCommodity = 16,

            /// <summary>
            /// Enum RateLimited for value: rateLimited
            /// </summary>
            [EnumMember(Value = "rateLimited")]
            RateLimited = 17,

            /// <summary>
            /// Enum InternalError for value: internalError
            /// </summary>
            [EnumMember(Value = "internalError")]
            InternalError = 18,

            /// <summary>
            /// Enum SourceUnavailable for value: sourceUnavailable
            /// </summary>
            [EnumMember(Value = "sourceUnavailable")]
            SourceUnavailable = 19
        }


        /// <summary>
        /// Stable, machine-readable, and safe to branch on. New codes may be added over time, so handle an unrecognised &#x60;code&#x60; by its HTTP &#x60;status&#x60;.  | Code | Status | Number | Meaning | |- --|- --|- --|- --| | &#x60;invalidRequest&#x60; | 400 | 3070 | Malformed JSON, a schema violation, or a non-blank &#x60;destinationRegion&#x60; for a destination other than &#x60;US&#x60;/&#x60;CA&#x60; | | &#x60;missingCommodity&#x60; | 400 | 3005 | &#x60;commodity&#x60; or &#x60;commodity.title&#x60; absent | | &#x60;missingParty&#x60; | 400 | 3005 | No party supplied, or a party missing &#x60;name&#x60;/&#x60;partyType&#x60; | | &#x60;destinationRegionRequired&#x60; | 400 | 3005 | Absent or blank for a &#x60;US&#x60; or &#x60;CA&#x60; destination | | &#x60;invalidDestinationRegion&#x60; | 400 | 3070 | For a &#x60;US&#x60; or &#x60;CA&#x60; destination, a region that is not one of that country&#39;s codes (&#x60;NY&#x60; with &#x60;CA&#x60;, &#x60;CA-ON&#x60;) | | &#x60;unauthorized&#x60; | 401 | 3034 | Missing, expired, or invalid credentials | | &#x60;forbidden&#x60; | 403 | 3031 | Credentials valid but the account is not authorized for this operation | | &#x60;notFound&#x60; | 404 | 3070 | No endpoint is published at the path | | &#x60;methodNotAllowed&#x60; | 405 | 3070 | The path does not offer the method; &#x60;Allow&#x60; lists what it does | | &#x60;notAcceptable&#x60; | 406 | 3070 | &#x60;Accept&#x60; does not allow &#x60;application/json&#x60; | | &#x60;unsupportedMediaType&#x60; | 415 | 3070 | &#x60;Content-Type&#x60; is not &#x60;application/json&#x60; | | &#x60;insufficientDetail&#x60; | 422 | 3106 | Input understood but too thin to produce a result | | &#x60;unknownCountry&#x60; | 422 | 3107 | Destination country not supported — the same code on every endpoint | | &#x60;unknownHsCode&#x60; | 422 | 3102 | Code absent from the destination schedule | | &#x60;unsupportedRoute&#x60; | 422 | 3104 | The source cannot answer for this trade lane or code | | &#x60;unclassifiableCommodity&#x60; | 422 | 3106 | The classifier declined to place the product — &#x60;mode: enhanced&#x60; on &#x60;/hs-classifications&#x60;, or a &#x60;/calculations&#x60; line without &#x60;hsCode&#x60;. Never returned for &#x60;mode: fast&#x60; | | &#x60;rateLimited&#x60; | 429 | 3004 | Quota exceeded | | &#x60;internalError&#x60; | 500 | 3050 | Unexpected server-side failure | | &#x60;sourceUnavailable&#x60; | 503 | 3209 | A required data source was temporarily unavailable | 
        /// </summary>
        /// <value>Stable, machine-readable, and safe to branch on. New codes may be added over time, so handle an unrecognised &#x60;code&#x60; by its HTTP &#x60;status&#x60;.  | Code | Status | Number | Meaning | |- --|- --|- --|- --| | &#x60;invalidRequest&#x60; | 400 | 3070 | Malformed JSON, a schema violation, or a non-blank &#x60;destinationRegion&#x60; for a destination other than &#x60;US&#x60;/&#x60;CA&#x60; | | &#x60;missingCommodity&#x60; | 400 | 3005 | &#x60;commodity&#x60; or &#x60;commodity.title&#x60; absent | | &#x60;missingParty&#x60; | 400 | 3005 | No party supplied, or a party missing &#x60;name&#x60;/&#x60;partyType&#x60; | | &#x60;destinationRegionRequired&#x60; | 400 | 3005 | Absent or blank for a &#x60;US&#x60; or &#x60;CA&#x60; destination | | &#x60;invalidDestinationRegion&#x60; | 400 | 3070 | For a &#x60;US&#x60; or &#x60;CA&#x60; destination, a region that is not one of that country&#39;s codes (&#x60;NY&#x60; with &#x60;CA&#x60;, &#x60;CA-ON&#x60;) | | &#x60;unauthorized&#x60; | 401 | 3034 | Missing, expired, or invalid credentials | | &#x60;forbidden&#x60; | 403 | 3031 | Credentials valid but the account is not authorized for this operation | | &#x60;notFound&#x60; | 404 | 3070 | No endpoint is published at the path | | &#x60;methodNotAllowed&#x60; | 405 | 3070 | The path does not offer the method; &#x60;Allow&#x60; lists what it does | | &#x60;notAcceptable&#x60; | 406 | 3070 | &#x60;Accept&#x60; does not allow &#x60;application/json&#x60; | | &#x60;unsupportedMediaType&#x60; | 415 | 3070 | &#x60;Content-Type&#x60; is not &#x60;application/json&#x60; | | &#x60;insufficientDetail&#x60; | 422 | 3106 | Input understood but too thin to produce a result | | &#x60;unknownCountry&#x60; | 422 | 3107 | Destination country not supported — the same code on every endpoint | | &#x60;unknownHsCode&#x60; | 422 | 3102 | Code absent from the destination schedule | | &#x60;unsupportedRoute&#x60; | 422 | 3104 | The source cannot answer for this trade lane or code | | &#x60;unclassifiableCommodity&#x60; | 422 | 3106 | The classifier declined to place the product — &#x60;mode: enhanced&#x60; on &#x60;/hs-classifications&#x60;, or a &#x60;/calculations&#x60; line without &#x60;hsCode&#x60;. Never returned for &#x60;mode: fast&#x60; | | &#x60;rateLimited&#x60; | 429 | 3004 | Quota exceeded | | &#x60;internalError&#x60; | 500 | 3050 | Unexpected server-side failure | | &#x60;sourceUnavailable&#x60; | 503 | 3209 | A required data source was temporarily unavailable | </value>
        /// <example>invalidRequest</example>
        [DataMember(Name = "code", IsRequired = true, EmitDefaultValue = true)]
        public CodeEnum Code { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="Problem" /> class.
        /// </summary>
        [JsonConstructorAttribute]
        protected Problem() { }
        /// <summary>
        /// Initializes a new instance of the <see cref="Problem" /> class.
        /// </summary>
        /// <param name="type">type (required).</param>
        /// <param name="title">title (required).</param>
        /// <param name="status">status (required).</param>
        /// <param name="detail">detail.</param>
        /// <param name="instance">instance.</param>
        /// <param name="code">Stable, machine-readable, and safe to branch on. New codes may be added over time, so handle an unrecognised &#x60;code&#x60; by its HTTP &#x60;status&#x60;.  | Code | Status | Number | Meaning | |- --|- --|- --|- --| | &#x60;invalidRequest&#x60; | 400 | 3070 | Malformed JSON, a schema violation, or a non-blank &#x60;destinationRegion&#x60; for a destination other than &#x60;US&#x60;/&#x60;CA&#x60; | | &#x60;missingCommodity&#x60; | 400 | 3005 | &#x60;commodity&#x60; or &#x60;commodity.title&#x60; absent | | &#x60;missingParty&#x60; | 400 | 3005 | No party supplied, or a party missing &#x60;name&#x60;/&#x60;partyType&#x60; | | &#x60;destinationRegionRequired&#x60; | 400 | 3005 | Absent or blank for a &#x60;US&#x60; or &#x60;CA&#x60; destination | | &#x60;invalidDestinationRegion&#x60; | 400 | 3070 | For a &#x60;US&#x60; or &#x60;CA&#x60; destination, a region that is not one of that country&#39;s codes (&#x60;NY&#x60; with &#x60;CA&#x60;, &#x60;CA-ON&#x60;) | | &#x60;unauthorized&#x60; | 401 | 3034 | Missing, expired, or invalid credentials | | &#x60;forbidden&#x60; | 403 | 3031 | Credentials valid but the account is not authorized for this operation | | &#x60;notFound&#x60; | 404 | 3070 | No endpoint is published at the path | | &#x60;methodNotAllowed&#x60; | 405 | 3070 | The path does not offer the method; &#x60;Allow&#x60; lists what it does | | &#x60;notAcceptable&#x60; | 406 | 3070 | &#x60;Accept&#x60; does not allow &#x60;application/json&#x60; | | &#x60;unsupportedMediaType&#x60; | 415 | 3070 | &#x60;Content-Type&#x60; is not &#x60;application/json&#x60; | | &#x60;insufficientDetail&#x60; | 422 | 3106 | Input understood but too thin to produce a result | | &#x60;unknownCountry&#x60; | 422 | 3107 | Destination country not supported — the same code on every endpoint | | &#x60;unknownHsCode&#x60; | 422 | 3102 | Code absent from the destination schedule | | &#x60;unsupportedRoute&#x60; | 422 | 3104 | The source cannot answer for this trade lane or code | | &#x60;unclassifiableCommodity&#x60; | 422 | 3106 | The classifier declined to place the product — &#x60;mode: enhanced&#x60; on &#x60;/hs-classifications&#x60;, or a &#x60;/calculations&#x60; line without &#x60;hsCode&#x60;. Never returned for &#x60;mode: fast&#x60; | | &#x60;rateLimited&#x60; | 429 | 3004 | Quota exceeded | | &#x60;internalError&#x60; | 500 | 3050 | Unexpected server-side failure | | &#x60;sourceUnavailable&#x60; | 503 | 3209 | A required data source was temporarily unavailable |  (required).</param>
        /// <param name="number">A four-digit Avalara error number, fixed for each &#x60;code&#x60;. Quote it with &#x60;X-Correlation-ID&#x60; in support requests. Several codes share a number — for example &#x60;missingCommodity&#x60;, &#x60;missingParty&#x60; and &#x60;destinationRegionRequired&#x60; are all &#x60;3005&#x60; — so branch on &#x60;code&#x60;, not &#x60;number&#x60;.  (required).</param>
        public Problem(string type = default(string), string title = default(string), int status = default(int), string detail = default(string), string instance = default(string), CodeEnum code = default(CodeEnum), int number = default(int))
        {
            // to ensure "type" is required (not null)
            if (type == null)
            {
                throw new ArgumentNullException("type is a required property for Problem and cannot be null");
            }
            this.Type = type;
            // to ensure "title" is required (not null)
            if (title == null)
            {
                throw new ArgumentNullException("title is a required property for Problem and cannot be null");
            }
            this.Title = title;
            this.Status = status;
            this.Code = code;
            this.Number = number;
            this.Detail = detail;
            this.Instance = instance;
        }

        /// <summary>
        /// Gets or Sets Type
        /// </summary>
        /// <example>https://developer.avalara.com/problems/invalid-request</example>
        [DataMember(Name = "type", IsRequired = true, EmitDefaultValue = true)]
        public string Type { get; set; }

        /// <summary>
        /// Gets or Sets Title
        /// </summary>
        /// <example>Invalid Request</example>
        [DataMember(Name = "title", IsRequired = true, EmitDefaultValue = true)]
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets Status
        /// </summary>
        /// <example>400</example>
        [DataMember(Name = "status", IsRequired = true, EmitDefaultValue = true)]
        public int Status { get; set; }

        /// <summary>
        /// Gets or Sets Detail
        /// </summary>
        [DataMember(Name = "detail", EmitDefaultValue = false)]
        public string Detail { get; set; }

        /// <summary>
        /// Gets or Sets Instance
        /// </summary>
        /// <example>/api/v1/trade/hs-classifications</example>
        [DataMember(Name = "instance", EmitDefaultValue = false)]
        public string Instance { get; set; }

        /// <summary>
        /// A four-digit Avalara error number, fixed for each &#x60;code&#x60;. Quote it with &#x60;X-Correlation-ID&#x60; in support requests. Several codes share a number — for example &#x60;missingCommodity&#x60;, &#x60;missingParty&#x60; and &#x60;destinationRegionRequired&#x60; are all &#x60;3005&#x60; — so branch on &#x60;code&#x60;, not &#x60;number&#x60;. 
        /// </summary>
        /// <value>A four-digit Avalara error number, fixed for each &#x60;code&#x60;. Quote it with &#x60;X-Correlation-ID&#x60; in support requests. Several codes share a number — for example &#x60;missingCommodity&#x60;, &#x60;missingParty&#x60; and &#x60;destinationRegionRequired&#x60; are all &#x60;3005&#x60; — so branch on &#x60;code&#x60;, not &#x60;number&#x60;. </value>
        /// <example>3070</example>
        [DataMember(Name = "number", IsRequired = true, EmitDefaultValue = true)]
        public int Number { get; set; }

        /// <summary>
        /// Returns the string presentation of the object
        /// </summary>
        /// <returns>String presentation of the object</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("class Problem {\n");
            sb.Append("  Type: ").Append(Type).Append("\n");
            sb.Append("  Title: ").Append(Title).Append("\n");
            sb.Append("  Status: ").Append(Status).Append("\n");
            sb.Append("  Detail: ").Append(Detail).Append("\n");
            sb.Append("  Instance: ").Append(Instance).Append("\n");
            sb.Append("  Code: ").Append(Code).Append("\n");
            sb.Append("  Number: ").Append(Number).Append("\n");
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
