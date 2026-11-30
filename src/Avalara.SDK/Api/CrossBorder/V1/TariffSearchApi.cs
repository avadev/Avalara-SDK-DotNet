

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Mime;
using Avalara.SDK.Client;
using Avalara.SDK.Model.CrossBorder.V1;

namespace Avalara.SDK.Api.CrossBorder.V1
{
    /// <summary>
    /// Represents the Request object for the SearchTariffs API
    /// </summary>
    public class SearchTariffsRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public TariffSearchRequest TariffSearchRequest { get; set; }
        /// <summary>
        /// Optional client-supplied identifier used to trace a single logical operation across systems.  When supplied, the value is propagated unchanged to every Avalara service involved in servicing the call and returned unchanged in the &#x60;X-Correlation-ID&#x60; response header. When omitted, the server generates one and propagates that instead — so a correlation id is always present and always returned.  Opaque to the server: it does not affect routing, caching, or the computed result, and it carries no idempotency guarantee. Reusing a value across unrelated calls is permitted but makes tracing ambiguous. A UUID is recommended. 
        /// </summary>
        public string XCorrelationID { get; set; }
        /// <summary>
        /// Optional caller identification, used for support diagnostics and usage analytics.  Convention is &#x60;AppName; AppVersion; Adapter; AdapterVersion; MachineName&#x60; — any component may be omitted. Purely informational: it does not affect authentication, routing, or the computed result. 
        /// </summary>
        public string XAvalaraClient { get; set; }
    }


    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITariffSearchApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date
        /// </summary>
        /// <remarks>
        /// **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>List&lt;TariffSnapshot&gt;</returns>
        List<TariffSnapshot> SearchTariffs(SearchTariffsRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface ITariffSearchApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date
        /// </summary>
        /// <remarks>
        /// **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TariffSnapshot&gt;</returns>
        System.Threading.Tasks.Task<List<TariffSnapshot>> SearchTariffsAsync(SearchTariffsRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class TariffSearchApi : ITariffSearchApiSync, ITariffSearchApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="TariffSearchApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public TariffSearchApi(Avalara.SDK.Client.IApiClient client)
        {
             SetConfiguration(client);
             this.ExceptionFactory = Avalara.SDK.Client.Configuration.DefaultExceptionFactory;
        }       

        /// <summary>
        /// The client for accessing this underlying API.
        /// </summary>
        private Avalara.SDK.Client.IInternalApiClient Client { get; set; }

        /// <summary>
        /// Provides a factory method hook for the creation of exceptions.
        /// </summary>
        private Avalara.SDK.Client.ExceptionFactory ExceptionFactory
        {
            get
            {
                if (_exceptionFactory != null && _exceptionFactory.GetInvocationList().Length > 1)
                {
                    throw new InvalidOperationException("Multicast delegate for ExceptionFactory is unsupported.");
                }
                return _exceptionFactory;
            }
            set { _exceptionFactory = value; }
        }

        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>List&lt;TariffSnapshot&gt;</returns>
        public List<TariffSnapshot> SearchTariffs(SearchTariffsRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<List<TariffSnapshot>> localVarResponse = SearchTariffsWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of List&lt;TariffSnapshot&gt;</returns>
        private Avalara.SDK.Client.ApiResponse<List<TariffSnapshot>> SearchTariffsWithHttpInfo(SearchTariffsRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'TariffSearchRequest' is set
            if (requestParameters.TariffSearchRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.TariffSearchRequest' when calling TariffSearchApi->SearchTariffs");

            Avalara.SDK.Client.RequestOptions localVarRequestOptions = new Avalara.SDK.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json",
                "application/problem+json"
            };

            var localVarContentType = Avalara.SDK.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Avalara.SDK.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null && !localVarRequestOptions.HeaderParameters.ContainsKey("Accept")) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (requestParameters.XCorrelationID != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Correlation-ID", Avalara.SDK.Client.ClientUtils.ParameterToString(requestParameters.XCorrelationID)); // header parameter
            }
            if (requestParameters.XAvalaraClient != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Avalara-Client", Avalara.SDK.Client.ClientUtils.ParameterToString(requestParameters.XAvalaraClient)); // header parameter
            }
            localVarRequestOptions.Data = requestParameters.TariffSearchRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<List<TariffSnapshot>>("/api/v1/trade/tariff-search", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTariffs", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of List&lt;TariffSnapshot&gt;</returns>
        public async System.Threading.Tasks.Task<List<TariffSnapshot>> SearchTariffsAsync(SearchTariffsRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<List<TariffSnapshot>> localVarResponse = await SearchTariffsWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Get a product&#39;s duty rates, restrictions and trade-remedy orders by effective date **Returns dated tariff snapshots for one product: duty rates, restrictions and trade-remedy orders, dated across a window.** It is not a landed-cost calculation, since no value or quantity is involved. Use &#x60;POST /calculations&#x60; for amounts.  Given a lane and a tariff code, each snapshot gives the MFN rate, any punitive duties (IEEPA, Section 122, Section 232, Section 301) with the exemptions evaluated against your claims, preferential (FTA) rates, countervailing and anti-dumping duty orders, and import restrictions including PGA requirements. &#x60;effectiveRate&#x60; gives the total as one fraction where a single fraction describes it; otherwise &#x60;effectiveRateFormula&#x60; states it.  Send &#x60;startDate&#x60; and &#x60;endDate&#x60; to see how the duty changes over a window. The response is in date order: the first snapshot is the one in effect on &#x60;startDate&#x60;, followed by one for each later date in the window on which the tariff engine reports a change. It is not one snapshot per day, so a window with no change returns a single snapshot. Without &#x60;startDate&#x60; the window starts today; without &#x60;endDate&#x60; it runs through today. Omit both for a single snapshot at today&#39;s rates. The response is always an array, even when it holds one snapshot.  Every input rule is checked by the tariff engine, and &#x60;detail&#x60; always states the rule that was broken:  - &#x60;400 invalidRequest&#x60; for a malformed request: a missing required field, a value that is too   long or in the wrong format (including a date that is not &#x60;YYYY-MM-DD&#x60;), an &#x60;endDate&#x60;   before &#x60;startDate&#x60;, an unknown &#x60;shipmentType&#x60;, or a &#x60;section232Parameters&#x60; that is not an   object. - &#x60;422 unknownCountry&#x60; for a country code that is not recognised. - &#x60;422 unknownHsCode&#x60; for an &#x60;hsCode&#x60; that is not in the destination&#39;s schedule. - &#x60;422 unsupportedRoute&#x60; for a well-formed request the lane cannot answer: &#x60;postal&#x60; outside   the US, or an &#x60;ftaName&#x60; that matches none of the product&#39;s FTA rates.  Requires tariff search access on the caller&#39;s account, which is separate from access to &#x60;POST /calculations&#x60;. Without it, the call is &#x60;403 forbidden&#x60;.  Stateless compute: nothing is created or persisted and there is no resource URI, so the response carries **no &#x60;Location&#x60; header**. See *Stateless* in the introduction. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (List&lt;TariffSnapshot&gt;)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<List<TariffSnapshot>>> SearchTariffsWithHttpInfoAsync(SearchTariffsRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.TariffSearchRequest' is set
            if (requestParameters.TariffSearchRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.TariffSearchRequest' when calling TariffSearchApi->SearchTariffs");


            Avalara.SDK.Client.RequestOptions localVarRequestOptions = new Avalara.SDK.Client.RequestOptions();

            string[] _contentTypes = new string[] {
                "application/json"
            };

            // to determine the Accept header
            string[] _accepts = new string[] {
                "application/json",
                "application/problem+json"
            };


            var localVarContentType = Avalara.SDK.Client.ClientUtils.SelectHeaderContentType(_contentTypes);
            if (localVarContentType != null) localVarRequestOptions.HeaderParameters.Add("Content-Type", localVarContentType);

            var localVarAccept = Avalara.SDK.Client.ClientUtils.SelectHeaderAccept(_accepts);
            if (localVarAccept != null && !localVarRequestOptions.HeaderParameters.ContainsKey("Accept")) localVarRequestOptions.HeaderParameters.Add("Accept", localVarAccept);

            if (requestParameters.XCorrelationID != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Correlation-ID", Avalara.SDK.Client.ClientUtils.ParameterToString(requestParameters.XCorrelationID)); // header parameter
            }
            if (requestParameters.XAvalaraClient != null)
            {
                localVarRequestOptions.HeaderParameters.Add("X-Avalara-Client", Avalara.SDK.Client.ClientUtils.ParameterToString(requestParameters.XAvalaraClient)); // header parameter
            }
            localVarRequestOptions.Data = requestParameters.TariffSearchRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<List<TariffSnapshot>>("/api/v1/trade/tariff-search", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("SearchTariffs", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Set the configuration object in APIClient
        /// </summary>        
        private void SetConfiguration(IApiClient client)
        {
            if (client == null) throw new ArgumentNullException("ApiClient");
            if (client.Configuration == null) throw new ArgumentNullException("ApiClient.Configuration");

            this.Client = (IInternalApiClient)client;
            this.Client.SdkVersion = "26.11.0";
        }
        
    }

    
}
