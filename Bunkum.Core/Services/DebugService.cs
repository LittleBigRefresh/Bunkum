using System.Reflection;
using System.Text;
using Bunkum.Core.Database;
using Bunkum.Core.Endpoints.Debugging;
using Bunkum.Core.Extensions;
using Bunkum.Core.Responses;
using Bunkum.Listener.Request;
using NotEnoughLogs;

namespace Bunkum.Core.Services;

/// <summary>
/// Enables request logging and other debug features in Bunkum.
/// </summary>
/// <seealso cref="DebugRequestBodyAttribute"/>
/// <seealso cref="DebugResponseBodyAttribute"/>
public class DebugService : Service
{
    internal DebugService(Logger logger) : base(logger)
    {}

    /// <inheritdoc/>
    public override Response? OnRequestHandled(ListenerContext context, MethodInfo method, Lazy<IDatabaseContext> database)
    {
        if (method.HasCustomAttribute<DebugRequestBodyAttribute>())
        {
            context.InputStream.Seek(0, SeekOrigin.Begin);
            
            StreamReader reader = new(context.InputStream);
            string body = reader.ReadToEnd();
            this.Logger.LogDebug(BunkumCategory.Request, "Request body for {0} ({1} bytes):\n{2}", context.Uri.AbsolutePath, context.InputStream.Length, body);
            
            context.InputStream.Seek(0, SeekOrigin.Begin);
        }

        if (method.HasCustomAttribute<DebugRequestHeadersAttribute>())
        {
            List<string> headers = [];
            foreach (string? key in context.RequestHeaders.AllKeys)
            {
                if (string.IsNullOrWhiteSpace(key)) continue;
                headers.Add($"\t{key} = {context.RequestHeaders.Get(key)}");
            }

            this.Logger.LogDebug(BunkumCategory.Request, "Request headers for {0} (count: {1}):\n{2}", context.Uri.AbsolutePath, context.RequestHeaders.Count, string.Join('\n', headers));
        }
        
        return null;
    }
    
    /// <inheritdoc/>
    public override void AfterRequestHandled(ListenerContext context, Response? response, MethodInfo method, Lazy<IDatabaseContext> database)
    {
        if (response == null) return;

        if (method.HasCustomAttribute<DebugResponseBodyAttribute>())
        {
            string body = Encoding.UTF8.GetString(response.Value.Data);
            this.Logger.LogDebug(BunkumCategory.Request, "Response body for {0} ({1} bytes):\n{2}", context.Uri.AbsolutePath, response.Value.Data.Length, body);
        }

        if (method.HasCustomAttribute<DebugResponseHeadersAttribute>())
        {
            List<string> headers = [];
            foreach (KeyValuePair<string, string> headerPair in context.ResponseHeaders.ToList())
            {
                headers.Add($"\t{headerPair.Key} = {headerPair.Value}");
            }

            this.Logger.LogDebug(BunkumCategory.Request, "Response headers for {0} (count: {1}):\n{2}", context.Uri.AbsolutePath, context.ResponseHeaders.Count, string.Join('\n', headers));
        }
    }
}