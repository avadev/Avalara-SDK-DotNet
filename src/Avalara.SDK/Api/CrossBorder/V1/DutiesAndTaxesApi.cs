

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
    /// Represents the Request object for the CalculateLandedCost API
    /// </summary>
    public class CalculateLandedCostRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public CalculationRequest CalculationRequest { get; set; }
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
    public interface IDutiesAndTaxesApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Calculate duty, tax, and fees
        /// </summary>
        /// <remarks>
        /// Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>CalculationResponse</returns>
        CalculationResponse CalculateLandedCost(CalculateLandedCostRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDutiesAndTaxesApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Calculate duty, tax, and fees
        /// </summary>
        /// <remarks>
        /// Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalculationResponse</returns>
        System.Threading.Tasks.Task<CalculationResponse> CalculateLandedCostAsync(CalculateLandedCostRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class DutiesAndTaxesApi : IDutiesAndTaxesApiSync, IDutiesAndTaxesApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="DutiesAndTaxesApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public DutiesAndTaxesApi(Avalara.SDK.Client.IApiClient client)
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
        /// Calculate duty, tax, and fees Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>CalculationResponse</returns>
        public CalculationResponse CalculateLandedCost(CalculateLandedCostRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<CalculationResponse> localVarResponse = CalculateLandedCostWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Calculate duty, tax, and fees Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of CalculationResponse</returns>
        private Avalara.SDK.Client.ApiResponse<CalculationResponse> CalculateLandedCostWithHttpInfo(CalculateLandedCostRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'CalculationRequest' is set
            if (requestParameters.CalculationRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.CalculationRequest' when calling DutiesAndTaxesApi->CalculateLandedCost");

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
            localVarRequestOptions.Data = requestParameters.CalculationRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<CalculationResponse>("/api/v1/trade/calculations", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CalculateLandedCost", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Calculate duty, tax, and fees Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of CalculationResponse</returns>
        public async System.Threading.Tasks.Task<CalculationResponse> CalculateLandedCostAsync(CalculateLandedCostRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<CalculationResponse> localVarResponse = await CalculateLandedCostWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Calculate duty, tax, and fees Calculates the import duty, tax, and fees for a shipment, so you can show or collect the landed cost before the goods ship. Charges are returned per line and, for charges assessed once per shipment, at the shipment level.  **Note:** &#x60;countryOfOrigin&#x60; (COO) is optional on each item, but for the most accurate tariff calculation, provide it. The duty rate, preferential (FTA) eligibility, and antidumping exposure are all resolved against it; a line without it is priced with none of those origin-specific rates.  ## Gifts  Set &#x60;natureType&#x60; to &#x60;31&#x60; when the shipment is a gift: goods sent without payment. The destination&#39;s gift relief then decides the result, from the shipment&#39;s total goods value (&#x60;unitValue × quantity&#x60; over all items; shipping, handling, and insurance excluded) and each line&#39;s HS code.  | Gift | Result | |- --|- --| | Within the destination&#39;s gift limit | Duty and tax components are returned with &#x60;amount&#x60; &#x60;0.00&#x60;. Fees are still charged. | | Above the limit | Depends on the destination: duty relieved on some items, duty waived but tax charged, only the value above the limit charged, or the standard calculation. | | Contains goods the destination excludes from gift relief, such as alcohol or tobacco | No relief: the standard calculation. | | Destination without gift relief | The standard calculation. |  &#x60;additionalInfo&#x60; in the response gives the reason as a code, a colon, and a sentence, for example &#x60;GIFT_EXEMPT_US: No duties or taxes calculated because the gift is within the US limit of 100 USD.&#x60; Read the code; the sentence is display text.  A gift to &#x60;US&#x60; is quoted duty only, with no state sales tax; &#x60;destinationRegion&#x60; is still required. Any other &#x60;natureType&#x60;, or none, gives the standard calculation and no &#x60;additionalInfo&#x60;. Declare a shipment the recipient paid for as a sale (for example &#x60;11&#x60;), never as a gift. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (CalculationResponse)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<CalculationResponse>> CalculateLandedCostWithHttpInfoAsync(CalculateLandedCostRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.CalculationRequest' is set
            if (requestParameters.CalculationRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.CalculationRequest' when calling DutiesAndTaxesApi->CalculateLandedCost");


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
            localVarRequestOptions.Data = requestParameters.CalculationRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<CalculationResponse>("/api/v1/trade/calculations", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("CalculateLandedCost", localVarResponse);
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
