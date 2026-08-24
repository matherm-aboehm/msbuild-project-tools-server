using OmniSharp.Extensions.JsonRpc;
using OmniSharp.Extensions.LanguageServer.Server;
using OmniSharp.Extensions.LanguageServer.Protocol;
using OmniSharp.Extensions.LanguageServer.Protocol.Models;
using OmniSharp.Extensions.LanguageServer.Protocol.Server;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Threading.Tasks;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;

namespace MSBuildProjectTools.LanguageServer.Tests.Stubs
{
    using ILanguageServer = OmniSharp.Extensions.LanguageServer.Server.ILanguageServer;

    /// <summary>
    ///     A stub implementation of LSP's <see cref="ILanguageServer"/>.
    /// </summary>
    /// <remarks>
    ///     Can be used as a base class for more full-featured implementations.
    /// </remarks>
    public class StubLanguageServer
        : ILanguageServer
    {
        /// <summary>
        ///     Create a new <see cref="StubLanguageServer"/>.
        /// </summary>
        public StubLanguageServer()
        {
            Start = Observable.Return(ServerSettings);
            WasStarted = Start.ToTask();
        }

        /// <summary>
        ///     The initialisation parameters sent by the client.
        /// </summary>
        public virtual InitializeParams ClientSettings { get; } = new InitializeParams();

        /// <summary>
        ///     The initialisation result returned by the server.
        /// </summary>
        public virtual InitializeResult ServerSettings { get; } = new InitializeResult();

        public virtual IServiceProvider Services { get; }

        public virtual ILanguageServerConfiguration Configuration { get; }

        public virtual IObservable<InitializeResult> Start { get; }

        public virtual IObservable<bool> Shutdown { get; } = Observable.Return(false);

        public virtual IObservable<int> Exit { get; } = Observable.Return(0);

        public virtual Task<InitializeResult> WasStarted { get; }

        public virtual Task WasShutDown { get; } = Task.Delay(-1);

        public virtual Task WaitForExit => throw new NotImplementedException();

        public virtual ILanguageServerDocument Document => throw new NotImplementedException();

        public virtual ILanguageServerWindow Window => throw new NotImplementedException();

        public virtual ILanguageServerWorkspace Workspace => throw new NotImplementedException();

        public virtual ILanguageServerClient Client => throw new NotImplementedException();

        public virtual ProgressManager ProgressManager => throw new NotImplementedException();


        /// <summary>
        ///     Add a handler to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="handler">
        ///     The handler to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handler; when disposed, the handler is removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandler(IJsonRpcHandler handler)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            return Disposable.Empty;
        }

        /// <summary>
        ///     Add a handler for the specified method to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="method">
        ///     The method name.
        /// </param>
        /// <param name="handler">
        ///     The handler to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handler; when disposed, the handler is removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandler(string method, IJsonRpcHandler handler)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));

            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            return Disposable.Empty;
        }

        public virtual IDisposable AddHandler(string method, Func<IServiceProvider, IJsonRpcHandler> handlerFunc)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));

            if (handlerFunc == null)
                throw new ArgumentNullException(nameof(handlerFunc));

            return Disposable.Empty;
        }

        /// <summary>
        ///     Add a handler to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <typeparam name="T">
        ///     The type of the handler to add.
        /// </typeparam>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handler; when disposed, the handler is removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandler<T>() where T : IJsonRpcHandler
        {
            return Disposable.Empty;
        }

        /// <summary>
        ///     Add a handler for the specified method to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="method">
        ///     The method name.
        /// </param>
        /// <param name="handlerType">
        ///     The type of the handler to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handler; when disposed, the handler is removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandler(string method, Type handlerType)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));

            if (handlerType == null)
                throw new ArgumentNullException(nameof(handlerType));

            return Disposable.Empty;
        }

        /// <summary>
        ///     Add handlers to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="handlers">
        ///     The handlers to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handlers; when disposed, the handlers are removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandlers(IEnumerable<IJsonRpcHandler> handlers)
        {
            if (handlers == null)
                throw new ArgumentNullException(nameof(handlers));

            return Disposable.Empty;
        }

        /// <summary>
        ///     Add handlers to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="handlers">
        ///     The handlers to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handlers; when disposed, the handlers are removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandlers(params IJsonRpcHandler[] handlers)
        {
            if (handlers == null)
                throw new ArgumentNullException(nameof(handlers));

            return Disposable.Empty;
        }

        /// <summary>
        ///     Add handlers to the server's collection of JSON RPC handlers.
        /// </summary>
        /// <param name="handlerTypes">
        ///     The types of the handlers to add.
        /// </param>
        /// <returns>
        ///     An <see cref="IDisposable"/> representing the handlers; when disposed, the handlers are removed from the handler collection.
        /// </returns>
        public virtual IDisposable AddHandlers(params Type[] handlerTypes)
        {
            if (handlerTypes == null)
                throw new ArgumentNullException(nameof(handlerTypes));

            return Disposable.Empty;
        }

        public virtual IDisposable AddTextDocumentIdentifier(params ITextDocumentIdentifier[] handlers)
        {
            if (handlers == null)
                throw new ArgumentNullException(nameof(handlers));

            return Disposable.Empty;
        }

        public virtual IDisposable AddTextDocumentIdentifier<T>() where T : ITextDocumentIdentifier
        {
            return Disposable.Empty;
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting
        ///     unmanaged resources.
        /// </summary>
        public virtual void Dispose()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Retrieve the completion source for the request with the specified Id.
        /// </summary>
        /// <param name="id">
        ///     The request Id.
        /// </param>
        /// <returns>
        ///     The <see cref="TaskCompletionSource{TResult}"/>, or <c>null</c> if no outstanding request was found with the specified Id.
        /// </returns>
        public virtual TaskCompletionSource<JToken> GetRequest(long id)
        {
            return null;
        }

        /// <summary>
        ///     Send a notification to the client.
        /// </summary>
        /// <typeparam name="TNotification">
        ///     The notification payload data-type.
        /// </typeparam>
        /// <param name="method">
        ///     The notification method name.
        /// </param>
        /// <param name="notification">
        ///     The notification payload.
        /// </param>
        public virtual void SendNotification<TNotification>(string method, TNotification notification)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));
        }

        /// <summary>
        ///     Send a notification to the client.
        /// </summary>
        /// <param name="method">
        ///     The notification method name.
        /// </param>
        public virtual void SendNotification(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));
        }

        /// <summary>
        ///     Send a request to the client.
        /// </summary>
        /// <typeparam name="TRequest">
        ///     The request payload daya-type.
        /// </typeparam>
        /// <typeparam name="TResponse">
        ///     The response payload data-type.
        /// </typeparam>
        /// <param name="method">
        ///     The request method name.
        /// </param>
        /// <param name="request">
        ///     The request payload.
        /// </param>
        /// <returns>
        ///     The client's response.
        /// </returns>
        public virtual Task<TResponse> SendRequest<TRequest, TResponse>(string method, TRequest request)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));

            return Task.FromResult(
                default(TResponse)
            );
        }

        /// <summary>
        ///     Send a request to the client.
        /// </summary>
        /// <typeparam name="TRequest">
        ///     The request payload daya-type.
        /// </typeparam>
        /// <param name="method">
        ///     The request method name.
        /// </param>
        /// <param name="request">
        ///     The request payload.
        /// </param>
        public virtual Task SendRequest<TRequest>(string method, TRequest request)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        ///     Send a request to the client.
        /// </summary>
        /// <typeparam name="TResponse">
        ///     The response payload data-type.
        /// </typeparam>
        /// <param name="method">
        ///     The request method name.
        /// </param>
        /// <returns>
        ///     The client's response.
        /// </returns>
        public virtual Task<TResponse> SendRequest<TResponse>(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Argument cannot be null, empty, or entirely composed of whitespace: 'method'.", nameof(method));

            return Task.FromResult(
                default(TResponse)
            );
        }
    }
}
