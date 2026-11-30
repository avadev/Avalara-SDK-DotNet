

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
    /// Represents the Request object for the ScreenParties API
    /// </summary>
    public class ScreenPartiesRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public ScreeningRequest ScreeningRequest { get; set; }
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
    public interface IScreeningsApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Screen one or more parties against denied and restricted party lists
        /// </summary>
        /// <remarks>
        /// Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ScreeningResponse</returns>
        ScreeningResponse ScreenParties(ScreenPartiesRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IScreeningsApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Screen one or more parties against denied and restricted party lists
        /// </summary>
        /// <remarks>
        /// Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScreeningResponse</returns>
        System.Threading.Tasks.Task<ScreeningResponse> ScreenPartiesAsync(ScreenPartiesRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class ScreeningsApi : IScreeningsApiSync, IScreeningsApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="ScreeningsApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public ScreeningsApi(Avalara.SDK.Client.IApiClient client)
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
        /// Screen one or more parties against denied and restricted party lists Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ScreeningResponse</returns>
        public ScreeningResponse ScreenParties(ScreenPartiesRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<ScreeningResponse> localVarResponse = ScreenPartiesWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Screen one or more parties against denied and restricted party lists Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of ScreeningResponse</returns>
        private Avalara.SDK.Client.ApiResponse<ScreeningResponse> ScreenPartiesWithHttpInfo(ScreenPartiesRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'ScreeningRequest' is set
            if (requestParameters.ScreeningRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.ScreeningRequest' when calling ScreeningsApi->ScreenParties");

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
            localVarRequestOptions.Data = requestParameters.ScreeningRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<ScreeningResponse>("/api/v1/trade/screenings", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScreenParties", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Screen one or more parties against denied and restricted party lists Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ScreeningResponse</returns>
        public async System.Threading.Tasks.Task<ScreeningResponse> ScreenPartiesAsync(ScreenPartiesRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<ScreeningResponse> localVarResponse = await ScreenPartiesWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Screen one or more parties against denied and restricted party lists Screens one or more parties against denied and restricted party lists. Each party gets its own decision and matches, and a roll-up &#x60;decision&#x60; gives the most severe outcome. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (ScreeningResponse)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<ScreeningResponse>> ScreenPartiesWithHttpInfoAsync(ScreenPartiesRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.ScreeningRequest' is set
            if (requestParameters.ScreeningRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.ScreeningRequest' when calling ScreeningsApi->ScreenParties");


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
            localVarRequestOptions.Data = requestParameters.ScreeningRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<ScreeningResponse>("/api/v1/trade/screenings", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("ScreenParties", localVarResponse);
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
