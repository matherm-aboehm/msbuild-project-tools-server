using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OmniSharp.Extensions.Embedded.MediatR;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MSBuildProjectTools.LanguageServer.CustomProtocol
{
    /// <summary>
    ///     Custom Language Server Protocol extensions.
    /// </summary>
    public static class ProtocolExtensions
    {
        /// <summary>
        ///     Notify the language client that the language service is busy.
        /// </summary>
        /// <param name="router">
        ///     The language server used to route messages to the client.
        /// </param>
        /// <param name="message">
        ///     A message describing why the language service is busy.
        /// </param>
        public static void NotifyBusy(this ILanguageServer router, string message)
        {
            if (router == null)
                throw new ArgumentNullException(nameof(router));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'message'.", nameof(message));

            router.SendNotification("msbuild/busy", new BusyNotificationParams
            {
                IsBusy = true,
                Message = message
            });
        }

        /// <summary>
        ///     Notify the language client that the language service is no longer busy.
        /// </summary>
        /// <param name="router">
        ///     The language server used to route messages to the client.
        /// </param>
        /// <param name="message">
        ///     An optional message indicating the operation that was completed.
        /// </param>
        public static void ClearBusy(this ILanguageServer router, string message = null)
        {
            if (router == null)
                throw new ArgumentNullException(nameof(router));

            router.SendNotification("msbuild/busy", new BusyNotificationParams
            {
                IsBusy = false,
                Message = message
            });
        }

        private interface ITypedRequestHelper<TResponse>
        {
            Task<TResponse> SendRequest(ILanguageServer router, string method, IRequest<TResponse> request);
        }

        private class TypedRequestHelper<TRequest, TResponse> : ITypedRequestHelper<TResponse>
            where TRequest : IRequest<TResponse>
        {
            public static readonly TypedRequestHelper<TRequest, TResponse> Instance = new();
            public Task<TResponse> SendRequest(ILanguageServer router, string method, IRequest<TResponse> request)
            {
                return router.SendRequest<TRequest, TResponse>(method, (TRequest)request);
            }
        }

        private static class TypedRequestHelperCache<TResponse>
        {
            private static readonly ConcurrentDictionary<Type, ITypedRequestHelper<TResponse>> Helpers =
                new();
            public static ITypedRequestHelper<TResponse> GetHelperForRequestType(Type requestType)
            {
                return Helpers.GetOrAdd(requestType, key =>
                {
                    var helperType = typeof(TypedRequestHelper<,>).MakeGenericType(key, typeof(TResponse));
                    var instanceField = helperType.GetField("Instance");
                    return (ITypedRequestHelper<TResponse>)instanceField.GetValue(null);
                });
            }
        }

        /// <summary>
        ///     Send request message to the language client using request object itself as message parameters.
        /// </summary>
        /// <typeparam name="TResponse">
        ///     Type of the response this request message returns.
        /// </typeparam>
        /// <param name="router">
        ///     The language server used to route messages to the client.
        /// </param>
        /// <param name="method">
        ///     The method name of the request message.
        /// </param>
        /// <param name="request">
        ///     The request object used for message typing and parameters.
        /// </param>
        /// <returns>
        ///     An awaitable task which returns the response of the request message.
        /// </returns>
        public static Task<TResponse> SendTypedRequest<TResponse>(this ILanguageServer router, string method, IRequest<TResponse> request)
        {
            if (router == null)
                throw new ArgumentNullException(nameof(router));

            if (request == null)
                return router.SendRequest<TResponse>(method);

            var requestHelper = TypedRequestHelperCache<TResponse>.GetHelperForRequestType(request.GetType());
            return requestHelper.SendRequest(router, method, request);
        }

        /// <summary>
        ///     Update the configuration from the specified configuration-change notification.
        /// </summary>
        /// <param name="configuration">
        ///     The <see cref="Configuration"/> to update.
        /// </param>
        /// <param name="request">
        ///     The configuration-change notification.
        /// </param>
        public static void UpdateFrom(this Configuration configuration, DidChangeConfigurationObjectParams request)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.Settings?.SelectToken(Configuration.SectionName) is not JObject json)
                return;

            configuration.UpdateFrom(json);
        }

        /// <summary>
        ///     Update the configuration from the specified initialization request.
        /// </summary>
        /// <param name="configuration">
        ///     The <see cref="Configuration"/> to update.
        /// </param>
        /// <param name="request">
        ///     The initialization request.
        /// </param>
        public static void UpdateFrom(this Configuration configuration, InitializeParams request)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.InitializationOptions is not JToken initializationParameters)
                return;

            if (initializationParameters.SelectToken(Configuration.SectionName) is not JObject json)
                return;

            configuration.UpdateFrom(json);
        }

        /// <summary>
        ///     Update the configuration from the specified JSON.
        /// </summary>
        /// <param name="configuration">
        ///     The <see cref="Configuration"/> to update.
        /// </param>
        /// <param name="settingsJson">
        ///     A <see cref="JObject"/> representing the flattened settings JSON from VS Code.
        /// </param>
        public static void UpdateFrom(this Configuration configuration, JObject settingsJson)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            if (settingsJson == null)
                throw new ArgumentNullException(nameof(settingsJson));

            // Temporary workaround - JsonSerializer.Populate reuses existing HashSet.
            configuration.EnableExperimentalFeatures.Clear();

            using JsonReader reader = settingsJson.CreateReader();
            new JsonSerializer().Populate(reader, configuration);
        }
    }
}
