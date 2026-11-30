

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
    /// Represents the Request object for the PredictWeight API
    /// </summary>
    public class PredictWeightRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public WeightPredictionRequest WeightPredictionRequest { get; set; }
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
    public interface IWeightEstimatesApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Estimate a weight range for a product
        /// </summary>
        /// <remarks>
        /// Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>WeightPredictionResponse</returns>
        WeightPredictionResponse PredictWeight(PredictWeightRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IWeightEstimatesApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Estimate a weight range for a product
        /// </summary>
        /// <remarks>
        /// Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WeightPredictionResponse</returns>
        System.Threading.Tasks.Task<WeightPredictionResponse> PredictWeightAsync(PredictWeightRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class WeightEstimatesApi : IWeightEstimatesApiSync, IWeightEstimatesApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="WeightEstimatesApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public WeightEstimatesApi(Avalara.SDK.Client.IApiClient client)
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
        /// Estimate a weight range for a product Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>WeightPredictionResponse</returns>
        public WeightPredictionResponse PredictWeight(PredictWeightRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<WeightPredictionResponse> localVarResponse = PredictWeightWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Estimate a weight range for a product Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of WeightPredictionResponse</returns>
        private Avalara.SDK.Client.ApiResponse<WeightPredictionResponse> PredictWeightWithHttpInfo(PredictWeightRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'WeightPredictionRequest' is set
            if (requestParameters.WeightPredictionRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.WeightPredictionRequest' when calling WeightEstimatesApi->PredictWeight");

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
            localVarRequestOptions.Data = requestParameters.WeightPredictionRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<WeightPredictionResponse>("/api/v1/trade/weight-predictions", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PredictWeight", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Estimate a weight range for a product Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of WeightPredictionResponse</returns>
        public async System.Threading.Tasks.Task<WeightPredictionResponse> PredictWeightAsync(PredictWeightRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<WeightPredictionResponse> localVarResponse = await PredictWeightWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Estimate a weight range for a product Estimates the net weight range of a product from its description. Use it to fill &#x60;items[].weight&#x60; on &#x60;/api/v1/trade/calculations&#x60; when your catalogue has no weights; replace it with a measured weight before filing a declaration.  **Units and precision.** The estimate is always computed in **kilograms (kg)** and then converted to the &#x60;unit&#x60; you request (&#x60;g&#x60; &#x3D; kg × 1000). &#x60;unit&#x60; changes only how the range is expressed, never the estimate itself. Estimates come from coarse, log-spaced weight bands, each roughly 2.7× wider than the one below, so treat the result as a range rather than a point value. The model is calibrated for parcel-sized goods up to about 30 kg; estimates for heavier goods are unreliable. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (WeightPredictionResponse)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<WeightPredictionResponse>> PredictWeightWithHttpInfoAsync(PredictWeightRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.WeightPredictionRequest' is set
            if (requestParameters.WeightPredictionRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.WeightPredictionRequest' when calling WeightEstimatesApi->PredictWeight");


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
            localVarRequestOptions.Data = requestParameters.WeightPredictionRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<WeightPredictionResponse>("/api/v1/trade/weight-predictions", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("PredictWeight", localVarResponse);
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
