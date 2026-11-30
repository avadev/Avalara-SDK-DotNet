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
    /// ISO 3166-2 subdivision code without the country prefix — &#x60;QC&#x60;, not &#x60;CA-QC&#x60;.  The enum is the closed set of Canadian provinces and territories plus US states and the District of Columbia. US outlying territories (&#x60;PR&#x60;, &#x60;VI&#x60;, &#x60;GU&#x60;, &#x60;AS&#x60;, &#x60;MP&#x60;) are not included; they operate separate tax regimes and are out of scope.  No code is shared between the two countries, but validity is still country-dependent: for a &#x60;US&#x60; or &#x60;CA&#x60; destination the value must be one of that country&#39;s codes, matched case-insensitively and ignoring surrounding spaces (&#x60;on&#x60; is read as &#x60;ON&#x60;). Anything else is rejected with &#x60;400 invalidDestinationRegion&#x60; — the other country&#39;s code (&#x60;NY&#x60; with &#x60;CA&#x60;), a country-prefixed code (&#x60;CA-ON&#x60;), or an unknown one. The enum alone cannot express that constraint, so it is enforced server-side. For any other destination the field must be absent; see &#x60;destinationRegion&#x60;. 
    /// </summary>
    /// <value>ISO 3166-2 subdivision code without the country prefix — &#x60;QC&#x60;, not &#x60;CA-QC&#x60;.  The enum is the closed set of Canadian provinces and territories plus US states and the District of Columbia. US outlying territories (&#x60;PR&#x60;, &#x60;VI&#x60;, &#x60;GU&#x60;, &#x60;AS&#x60;, &#x60;MP&#x60;) are not included; they operate separate tax regimes and are out of scope.  No code is shared between the two countries, but validity is still country-dependent: for a &#x60;US&#x60; or &#x60;CA&#x60; destination the value must be one of that country&#39;s codes, matched case-insensitively and ignoring surrounding spaces (&#x60;on&#x60; is read as &#x60;ON&#x60;). Anything else is rejected with &#x60;400 invalidDestinationRegion&#x60; — the other country&#39;s code (&#x60;NY&#x60; with &#x60;CA&#x60;), a country-prefixed code (&#x60;CA-ON&#x60;), or an unknown one. The enum alone cannot express that constraint, so it is enforced server-side. For any other destination the field must be absent; see &#x60;destinationRegion&#x60;. </value>
    [JsonConverter(typeof(StringEnumConverter))]
    public enum RegionCode
    {
        /// <summary>
        /// Enum AB for value: AB
        /// </summary>
        [EnumMember(Value = "AB")]
        AB = 1,

        /// <summary>
        /// Enum BC for value: BC
        /// </summary>
        [EnumMember(Value = "BC")]
        BC = 2,

        /// <summary>
        /// Enum MB for value: MB
        /// </summary>
        [EnumMember(Value = "MB")]
        MB = 3,

        /// <summary>
        /// Enum NB for value: NB
        /// </summary>
        [EnumMember(Value = "NB")]
        NB = 4,

        /// <summary>
        /// Enum NL for value: NL
        /// </summary>
        [EnumMember(Value = "NL")]
        NL = 5,

        /// <summary>
        /// Enum NS for value: NS
        /// </summary>
        [EnumMember(Value = "NS")]
        NS = 6,

        /// <summary>
        /// Enum NT for value: NT
        /// </summary>
        [EnumMember(Value = "NT")]
        NT = 7,

        /// <summary>
        /// Enum NU for value: NU
        /// </summary>
        [EnumMember(Value = "NU")]
        NU = 8,

        /// <summary>
        /// Enum ON for value: ON
        /// </summary>
        [EnumMember(Value = "ON")]
        ON = 9,

        /// <summary>
        /// Enum PE for value: PE
        /// </summary>
        [EnumMember(Value = "PE")]
        PE = 10,

        /// <summary>
        /// Enum QC for value: QC
        /// </summary>
        [EnumMember(Value = "QC")]
        QC = 11,

        /// <summary>
        /// Enum SK for value: SK
        /// </summary>
        [EnumMember(Value = "SK")]
        SK = 12,

        /// <summary>
        /// Enum YT for value: YT
        /// </summary>
        [EnumMember(Value = "YT")]
        YT = 13,

        /// <summary>
        /// Enum AL for value: AL
        /// </summary>
        [EnumMember(Value = "AL")]
        AL = 14,

        /// <summary>
        /// Enum AK for value: AK
        /// </summary>
        [EnumMember(Value = "AK")]
        AK = 15,

        /// <summary>
        /// Enum AZ for value: AZ
        /// </summary>
        [EnumMember(Value = "AZ")]
        AZ = 16,

        /// <summary>
        /// Enum AR for value: AR
        /// </summary>
        [EnumMember(Value = "AR")]
        AR = 17,

        /// <summary>
        /// Enum CA for value: CA
        /// </summary>
        [EnumMember(Value = "CA")]
        CA = 18,

        /// <summary>
        /// Enum CO for value: CO
        /// </summary>
        [EnumMember(Value = "CO")]
        CO = 19,

        /// <summary>
        /// Enum CT for value: CT
        /// </summary>
        [EnumMember(Value = "CT")]
        CT = 20,

        /// <summary>
        /// Enum DE for value: DE
        /// </summary>
        [EnumMember(Value = "DE")]
        DE = 21,

        /// <summary>
        /// Enum DC for value: DC
        /// </summary>
        [EnumMember(Value = "DC")]
        DC = 22,

        /// <summary>
        /// Enum FL for value: FL
        /// </summary>
        [EnumMember(Value = "FL")]
        FL = 23,

        /// <summary>
        /// Enum GA for value: GA
        /// </summary>
        [EnumMember(Value = "GA")]
        GA = 24,

        /// <summary>
        /// Enum HI for value: HI
        /// </summary>
        [EnumMember(Value = "HI")]
        HI = 25,

        /// <summary>
        /// Enum ID for value: ID
        /// </summary>
        [EnumMember(Value = "ID")]
        ID = 26,

        /// <summary>
        /// Enum IL for value: IL
        /// </summary>
        [EnumMember(Value = "IL")]
        IL = 27,

        /// <summary>
        /// Enum IN for value: IN
        /// </summary>
        [EnumMember(Value = "IN")]
        IN = 28,

        /// <summary>
        /// Enum IA for value: IA
        /// </summary>
        [EnumMember(Value = "IA")]
        IA = 29,

        /// <summary>
        /// Enum KS for value: KS
        /// </summary>
        [EnumMember(Value = "KS")]
        KS = 30,

        /// <summary>
        /// Enum KY for value: KY
        /// </summary>
        [EnumMember(Value = "KY")]
        KY = 31,

        /// <summary>
        /// Enum LA for value: LA
        /// </summary>
        [EnumMember(Value = "LA")]
        LA = 32,

        /// <summary>
        /// Enum ME for value: ME
        /// </summary>
        [EnumMember(Value = "ME")]
        ME = 33,

        /// <summary>
        /// Enum MD for value: MD
        /// </summary>
        [EnumMember(Value = "MD")]
        MD = 34,

        /// <summary>
        /// Enum MA for value: MA
        /// </summary>
        [EnumMember(Value = "MA")]
        MA = 35,

        /// <summary>
        /// Enum MI for value: MI
        /// </summary>
        [EnumMember(Value = "MI")]
        MI = 36,

        /// <summary>
        /// Enum MN for value: MN
        /// </summary>
        [EnumMember(Value = "MN")]
        MN = 37,

        /// <summary>
        /// Enum MS for value: MS
        /// </summary>
        [EnumMember(Value = "MS")]
        MS = 38,

        /// <summary>
        /// Enum MO for value: MO
        /// </summary>
        [EnumMember(Value = "MO")]
        MO = 39,

        /// <summary>
        /// Enum MT for value: MT
        /// </summary>
        [EnumMember(Value = "MT")]
        MT = 40,

        /// <summary>
        /// Enum NE for value: NE
        /// </summary>
        [EnumMember(Value = "NE")]
        NE = 41,

        /// <summary>
        /// Enum NV for value: NV
        /// </summary>
        [EnumMember(Value = "NV")]
        NV = 42,

        /// <summary>
        /// Enum NH for value: NH
        /// </summary>
        [EnumMember(Value = "NH")]
        NH = 43,

        /// <summary>
        /// Enum NJ for value: NJ
        /// </summary>
        [EnumMember(Value = "NJ")]
        NJ = 44,

        /// <summary>
        /// Enum NM for value: NM
        /// </summary>
        [EnumMember(Value = "NM")]
        NM = 45,

        /// <summary>
        /// Enum NY for value: NY
        /// </summary>
        [EnumMember(Value = "NY")]
        NY = 46,

        /// <summary>
        /// Enum NC for value: NC
        /// </summary>
        [EnumMember(Value = "NC")]
        NC = 47,

        /// <summary>
        /// Enum ND for value: ND
        /// </summary>
        [EnumMember(Value = "ND")]
        ND = 48,

        /// <summary>
        /// Enum OH for value: OH
        /// </summary>
        [EnumMember(Value = "OH")]
        OH = 49,

        /// <summary>
        /// Enum OK for value: OK
        /// </summary>
        [EnumMember(Value = "OK")]
        OK = 50,

        /// <summary>
        /// Enum OR for value: OR
        /// </summary>
        [EnumMember(Value = "OR")]
        OR = 51,

        /// <summary>
        /// Enum PA for value: PA
        /// </summary>
        [EnumMember(Value = "PA")]
        PA = 52,

        /// <summary>
        /// Enum RI for value: RI
        /// </summary>
        [EnumMember(Value = "RI")]
        RI = 53,

        /// <summary>
        /// Enum SC for value: SC
        /// </summary>
        [EnumMember(Value = "SC")]
        SC = 54,

        /// <summary>
        /// Enum SD for value: SD
        /// </summary>
        [EnumMember(Value = "SD")]
        SD = 55,

        /// <summary>
        /// Enum TN for value: TN
        /// </summary>
        [EnumMember(Value = "TN")]
        TN = 56,

        /// <summary>
        /// Enum TX for value: TX
        /// </summary>
        [EnumMember(Value = "TX")]
        TX = 57,

        /// <summary>
        /// Enum UT for value: UT
        /// </summary>
        [EnumMember(Value = "UT")]
        UT = 58,

        /// <summary>
        /// Enum VT for value: VT
        /// </summary>
        [EnumMember(Value = "VT")]
        VT = 59,

        /// <summary>
        /// Enum VA for value: VA
        /// </summary>
        [EnumMember(Value = "VA")]
        VA = 60,

        /// <summary>
        /// Enum WA for value: WA
        /// </summary>
        [EnumMember(Value = "WA")]
        WA = 61,

        /// <summary>
        /// Enum WV for value: WV
        /// </summary>
        [EnumMember(Value = "WV")]
        WV = 62,

        /// <summary>
        /// Enum WI for value: WI
        /// </summary>
        [EnumMember(Value = "WI")]
        WI = 63,

        /// <summary>
        /// Enum WY for value: WY
        /// </summary>
        [EnumMember(Value = "WY")]
        WY = 64
    }

}
