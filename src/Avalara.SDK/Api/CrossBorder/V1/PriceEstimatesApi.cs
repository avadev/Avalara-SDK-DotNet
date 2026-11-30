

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
    /// Represents the Request object for the PredictPrice API
    /// </summary>
    public class PredictPriceRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public PricePredictionRequest PricePredictionRequest { get; set; }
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
    public interface IPriceEstimatesApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Estimate a market price range for a product
        /// </summary>
        /// <remarks>
        /// Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>PricePredictionResponse</returns>
        PricePredictionResponse PredictPrice(PredictPriceRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IPriceEstimatesApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Estimate a market price range for a product
        /// </summary>
        /// <remarks>
        /// Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PricePredictionResponse</returns>
        System.Threading.Tasks.Task<PricePredictionResponse> PredictPriceAsync(PredictPriceRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class PriceEstimatesApi : IPriceEstimatesApiSync, IPriceEstimatesApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="PriceEstimatesApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public PriceEstimatesApi(Avalara.SDK.Client.IApiClient client)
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
        /// Estimate a market price range for a product Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>PricePredictionResponse</returns>
        public PricePredictionResponse PredictPrice(PredictPriceRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<PricePredictionResponse> localVarResponse = PredictPriceWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Estimate a market price range for a product Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of PricePredictionResponse</returns>
        private Avalara.SDK.Client.ApiResponse<PricePredictionResponse> PredictPriceWithHttpInfo(PredictPriceRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'PricePredictionRequest' is set
            if (requestParameters.PricePredictionRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.PricePredictionRequest' when calling PriceEstimatesApi->PredictPrice");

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
            localVarRequestOptions.Data = requestParameters.PricePredictionRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<PricePredictionResponse>("/api/v1/trade/price-predictions", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PredictPrice", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Estimate a market price range for a product Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of PricePredictionResponse</returns>
        public async System.Threading.Tasks.Task<PricePredictionResponse> PredictPriceAsync(PredictPriceRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<PricePredictionResponse> localVarResponse = await PredictPriceWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Estimate a market price range for a product Estimates a typical market price range for a product from its description. This is a market estimate, not a transaction value: never use it as a declared value.  The predictor estimates in its own currency (US dollars today), and the figures are converted to the &#x60;currency&#x60; you request at the current exchange rate, so &#x60;priceRange&#x60; is in that currency. A request in the predictor&#39;s own currency, &#x60;USD&#x60; by default, needs no conversion. If the exchange rate cannot be obtained the request fails with &#x60;503 sourceUnavailable&#x60;; the response never carries figures in one currency under another currency&#39;s label. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (PricePredictionResponse)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<PricePredictionResponse>> PredictPriceWithHttpInfoAsync(PredictPriceRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.PricePredictionRequest' is set
            if (requestParameters.PricePredictionRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.PricePredictionRequest' when calling PriceEstimatesApi->PredictPrice");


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
            localVarRequestOptions.Data = requestParameters.PricePredictionRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<PricePredictionResponse>("/api/v1/trade/price-predictions", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PredictPrice", localVarResponse);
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
