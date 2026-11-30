using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Storage.Host;

/// <summary>
/// A stand-in for <c>CPH</c>. <c>IInlineInvokeProxy</c> is too big for a hand-written double, so this proxy records every
/// call and lets a handler answer it. An exception of the handler reaches the caller like an exception of the host.
/// </summary>
public sealed class CphProxy : RealProxy
{
    private readonly Func<string, object?[], object?> _handler;

    private CphProxy(Func<string, object?[], object?> handler)
        : base(typeof(IInlineInvokeProxy))
    {
        _handler = handler;
    }

    /// <summary>Every call as the method name and its arguments, in order.</summary>
    public List<(string Method, object?[] Arguments)> Calls { get; } = new();

    /// <summary>Creates the proxy. <paramref name="handler"/> gets the method name and the arguments and returns the result.</summary>
    public static (IInlineInvokeProxy Cph, CphProxy Proxy) Create(Func<string, object?[], object?> handler)
    {
        var proxy = new CphProxy(handler);
        return ((IInlineInvokeProxy)proxy.GetTransparentProxy()!, proxy);
    }

    public override IMessage Invoke(IMessage msg)
    {
        var call = (IMethodCallMessage)msg;
        object?[] arguments = call.Args;
        Calls.Add((call.MethodName, arguments));
        try
        {
            object? result = _handler(call.MethodName, arguments);
            return new ReturnMessage(result, null, 0, call.LogicalCallContext, call);
        }
        catch (Exception exception)
        {
            return new ReturnMessage(exception, call);
        }
    }
}
