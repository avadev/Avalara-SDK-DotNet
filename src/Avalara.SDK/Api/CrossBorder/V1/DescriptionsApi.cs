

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
    /// Represents the Request object for the EnhanceDescription API
    /// </summary>
    public class EnhanceDescriptionRequestSdk {
        /// <summary>
        /// 
        /// </summary>
        public DescriptionEnhanceRequest DescriptionEnhanceRequest { get; set; }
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
    public interface IDescriptionsApiSync 
    {
        #region Synchronous Operations
        /// <summary>
        /// Enhance a plain product description into a customs-ready one
        /// </summary>
        /// <remarks>
        /// Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>DescriptionEnhanceResponse</returns>
        DescriptionEnhanceResponse EnhanceDescription(EnhanceDescriptionRequestSdk requestParameters);

        #endregion Synchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public interface IDescriptionsApiAsync 
    {
        #region Asynchronous Operations
        /// <summary>
        /// Enhance a plain product description into a customs-ready one
        /// </summary>
        /// <remarks>
        /// Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </remarks>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DescriptionEnhanceResponse</returns>
        System.Threading.Tasks.Task<DescriptionEnhanceResponse> EnhanceDescriptionAsync(EnhanceDescriptionRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken));

        #endregion Asynchronous Operations
    }

    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public partial class DescriptionsApi : IDescriptionsApiSync, IDescriptionsApiAsync
    {
        private Avalara.SDK.Client.ExceptionFactory _exceptionFactory = (name, response) => null;
		
        /// <summary>
        /// Initializes a new instance of the <see cref="DescriptionsApi"/> class
        /// using a Configuration object and client instance.
        /// <param name="client">The client interface for API access.</param>
        /// </summary>
        public DescriptionsApi(Avalara.SDK.Client.IApiClient client)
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
        /// Enhance a plain product description into a customs-ready one Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>DescriptionEnhanceResponse</returns>
        public DescriptionEnhanceResponse EnhanceDescription(EnhanceDescriptionRequestSdk requestParameters)
        {
            Avalara.SDK.Client.ApiResponse<DescriptionEnhanceResponse> localVarResponse = EnhanceDescriptionWithHttpInfo(requestParameters);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enhance a plain product description into a customs-ready one Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <returns>ApiResponse of DescriptionEnhanceResponse</returns>
        private Avalara.SDK.Client.ApiResponse<DescriptionEnhanceResponse> EnhanceDescriptionWithHttpInfo(EnhanceDescriptionRequestSdk requestParameters)
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'DescriptionEnhanceRequest' is set
            if (requestParameters.DescriptionEnhanceRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.DescriptionEnhanceRequest' when calling DescriptionsApi->EnhanceDescription");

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
            localVarRequestOptions.Data = requestParameters.DescriptionEnhanceRequest;

            // make the HTTP request
            var localVarResponse = this.Client.Post<DescriptionEnhanceResponse>("/api/v1/trade/descriptions", localVarRequestOptions, requiredScopes, AvalaraMicroservice.CrossBorder);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnhanceDescription", localVarResponse);
                if (_exception != null) throw _exception;
            }

            return localVarResponse;
        }

        /// <summary>
        /// Enhance a plain product description into a customs-ready one Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of DescriptionEnhanceResponse</returns>
        public async System.Threading.Tasks.Task<DescriptionEnhanceResponse> EnhanceDescriptionAsync(EnhanceDescriptionRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            Avalara.SDK.Client.ApiResponse<DescriptionEnhanceResponse> localVarResponse = await EnhanceDescriptionWithHttpInfoAsync(requestParameters, cancellationToken).ConfigureAwait(false);
            return localVarResponse.Data;
        }

        /// <summary>
        /// Enhance a plain product description into a customs-ready one Rewrites a plain product description into a customs-grade one that names the material, construction, and use. Generated text, not a determination: review it before filing. 
        /// </summary>
        /// <exception cref="Avalara.SDK.Client.ApiException">Thrown when fails to make API call</exception>
        /// <param name="requestParameters">Request Object for the API</param>
        /// <param name="cancellationToken">Cancellation Token to cancel the request.</param>
        /// <returns>Task of ApiResponse (DescriptionEnhanceResponse)</returns>
        private async System.Threading.Tasks.Task<Avalara.SDK.Client.ApiResponse<DescriptionEnhanceResponse>> EnhanceDescriptionWithHttpInfoAsync(EnhanceDescriptionRequestSdk requestParameters, System.Threading.CancellationToken cancellationToken = default(System.Threading.CancellationToken))
        {
            //OAuth2 Scopes
            String requiredScopes = "";
            // verify the required parameter 'requestParameters.DescriptionEnhanceRequest' is set
            if (requestParameters.DescriptionEnhanceRequest == null)
                throw new Avalara.SDK.Client.ApiException(400, "Missing required parameter 'requestParameters.DescriptionEnhanceRequest' when calling DescriptionsApi->EnhanceDescription");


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
            localVarRequestOptions.Data = requestParameters.DescriptionEnhanceRequest;

            // make the HTTP request
			var localVarResponse = await this.Client.PostAsync<DescriptionEnhanceResponse>("/api/v1/trade/descriptions", localVarRequestOptions, cancellationToken, requiredScopes, AvalaraMicroservice.CrossBorder).ConfigureAwait(false);

            if (this.ExceptionFactory != null)
            {
                Exception _exception = this.ExceptionFactory("EnhanceDescription", localVarResponse);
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
