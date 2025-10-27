// using System.ComponentModel.DataAnnotations;
// using System.Net;
// using System.Net.WebSockets;

// namespace chat_app_c
// {
//     public class Server
//     {
//         private int count = 0;

//         private WebSocketConnectionManager webSocketConnectionManager;
//         private WebSocketHandler webSocketHandler;
//         private SubscriptionService _subscriptionService;
//         private RequestValidator _requestValidator;

//         public Server(WebSocketConnectionManager webSocketConnectionManager,
//                         WebSocketHandler webSocketHandler,
//                         SubscriptionService subscriptionService,
//                         RequestValidator requestValidator)
//         {
//             this.webSocketConnectionManager = webSocketConnectionManager;
//             this.webSocketHandler = webSocketHandler;
//             this._subscriptionService = subscriptionService;
//             this._requestValidator = requestValidator;
//         }

//         public async Task Start(string listenerPrefix)
//         {
//             HttpListener listener = new HttpListener();
//             listener.Prefixes.Add(listenerPrefix);
//             listener.Start();
//             webSocketConnectionManager = new WebSocketConnectionManager();

//             Console.WriteLine("Listening...");

//             while (true)
//             {
//                 HttpListenerContext listenerContext = await listener.GetContextAsync();
//                 if (listenerContext.Request.IsWebSocketRequest)
//                 {
//                     ProcessRequest(listenerContext);
//                 }
//                 else
//                 {
//                     listenerContext.Response.StatusCode = 400;
//                     listenerContext.Response.Close();
//                 }
//             }
//         }


//         //### Accepting WebSocket connections
//         // Calling `AcceptWebSocketAsync` on the `HttpListenerContext` will accept the WebSocket connection, sending the required 101 response to the client
//         // and return an instance of `WebSocketContext`. This class captures relevant information available at the time of the request and is a read-only 
//         // type - you cannot perform any actual IO operations such as sending or receiving using the `WebSocketContext`. These operations can be 
//         // performed by accessing the `System.Net.WebSocket` instance via the `WebSocketContext.WebSocket` property.        
//         private async void ProcessRequest(HttpListenerContext listenerContext)
//         {

//             WebSocketContext webSocketContext = null;
//             try
//             {
//                 // When calling `AcceptWebSocketAsync` the negotiated subprotocol must be specified. This sample assumes that no subprotocol 
//                 // was requested. 
//                 // _requestValidator.Validate(listenerContext.Request);
//                 webSocketContext = await listenerContext.AcceptWebSocketAsync(subProtocol: null);
//                 Interlocked.Increment(ref count);
//                 Console.WriteLine("Processed: {0}", count);
//             }
//             catch (ValidationException v)
//             {
//                 // The upgrade process failed somehow. For simplicity lets assume it was a failure on the part of the server and indicate this using 500.
//                 listenerContext.Response.StatusCode = 400;
//                 listenerContext.Response.Close();
//                 Console.WriteLine("Exception: {0}", v);
//                 return;
//             }
//             catch (Exception e)
//             {
//                 // The upgrade process failed somehow. For simplicity lets assume it was a failure on the part of the server and indicate this using 500.
//                 listenerContext.Response.StatusCode = 500;
//                 listenerContext.Response.Close();
//                 Console.WriteLine("Exception: {0}", e);
//                 return;
//             }

//             WebSocket webSocket = webSocketContext.WebSocket;

//             // string connectionId = webSocketConnectionManager.AddConnection(webSocket, listenerContext.Request.Headers["UserId"]);

//             try
//             {
//                 //### Receiving
//                 // Define a receive buffer to hold data received on the WebSocket connection. The buffer will be reused as we only need to hold on to the data
//                 // long enough to send it back to the sender.
//                 byte[] receiveBuffer = new byte[1024];

//                 // While the WebSocket connection remains open run a simple loop that receives data and sends it back.
//                 while (webSocket.State == WebSocketState.Open)
//                 {
//                     // await webSocketHandler.HandleAsync(listenerContext, webSocket);
//                 }
//             }
//             catch (Exception e)
//             {
//                 // Just log any exceptions to the console. Pretty much any exception that occurs when calling `SendAsync`/`ReceiveAsync`/`CloseAsync` is unrecoverable in that it will abort the connection and leave the `WebSocket` instance in an unusable state.
//                 Console.WriteLine("Exception: {0}", e);
//             }
//             finally
//             {
//                 // Clean up by disposing the WebSocket once it is closed/aborted.
//                 if (webSocket != null)
//                     webSocket.Dispose();
//             }
//         }
//     }

//     // This extension method wraps the BeginGetContext / EndGetContext methods on HttpListener as a Task, using a helper function from the Task Parallel Library (TPL).
//     // This makes it easy to use HttpListener with the C# 5 asynchrony features.
//     public static class HelperExtensions
//     {
//         public static Task GetContextAsync(this HttpListener listener)
//         {
//             return Task.Factory.FromAsync<HttpListenerContext>(listener.BeginGetContext, listener.EndGetContext, TaskCreationOptions.None);
//         }
//     }

// }
