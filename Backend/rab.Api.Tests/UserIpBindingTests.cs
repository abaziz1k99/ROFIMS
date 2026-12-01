using Identity.Models;
using Identity.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using Xunit;

namespace rab.Api.Tests;

public class UserIpBindingTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("  ", null)]
    [InlineData(" 192.168.0.10 ", "192.168.0.10")]
    [InlineData("0.0.0.0", "0.0.0.0")]
    [InlineData("255.255.255.255", "255.255.255.255")]
    public void NormalizesOptionalIpv4(string input, string expected)
    {
        Assert.True(UserIpBinding.TryNormalize(input, out var normalized));
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("256.1.1.1")]
    [InlineData("192.168.01.1")]
    [InlineData("127.1")]
    [InlineData("2130706433")]
    [InlineData("0x7f.0.0.1")]
    [InlineData("::1")]
    [InlineData("::ffff:192.168.0.10")]
    [InlineData("192.168.0.10:80")]
    [InlineData("192.168.0.0/24")]
    [InlineData("192.168.0.1,192.168.0.2")]
    [InlineData("localhost")]
    public void RejectsAnythingOtherThanFullDottedDecimalIpv4(string input) =>
        Assert.False(UserIpBinding.TryNormalize(input, out _));

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(" ", "::1", true)]
    [InlineData("192.168.0.10", "192.168.0.10", true)]
    [InlineData("192.168.0.10", "::ffff:192.168.0.10", true)]
    [InlineData("192.168.0.10", "192.168.0.11", false)]
    [InlineData("127.0.0.1", "::1", true)]
    [InlineData("192.168.0.10", "::1", false)]
    [InlineData("127.0.0.1", "2001:db8::1", false)]
    [InlineData("192.168.0.10", null, false)]
    [InlineData("invalid stored binding", "192.168.0.10", false)]
    public void EnforcesExactAddressAndFailsClosed(string binding, string remoteIp, bool allowed) =>
        Assert.Equal(allowed, UserIpBinding.IsAllowed(binding, remoteIp));

    [Theory]
    [InlineData("::1", "127.0.0.1")]
    [InlineData("127.0.0.1", "127.0.0.1")]
    [InlineData("::ffff:192.168.0.10", "192.168.0.10")]
    [InlineData("2001:db8::1", "2001:db8::1")]
    public void NormalizesOnlyLoopbackAndMappedClientAddresses(string observed, string expected)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse(observed);
        Assert.Equal(expected, UserIpBinding.GetClientIp(context));
    }

    [Fact]
    public void DistinguishesOmissionFromExplicitClearing()
    {
        Assert.False(JsonSerializer.Deserialize<UserModel>("{}").IpAddressSpecified);
        var cleared = JsonSerializer.Deserialize<UserModel>("{\"IpAddress\":null}");
        Assert.True(cleared.IpAddressSpecified);
        Assert.Null(cleared.IpAddress);
        Assert.DoesNotContain("IpAddressSpecified", JsonSerializer.Serialize(cleared));
        Assert.Equal("192.168.0.10", UserListItemModel.Projection.Compile()(new ApplicationUser { IpAddress = "192.168.0.10" }).IpAddress);
    }

    [Theory]
    [InlineData("203.0.113.20", false, "203.0.113.20")]
    [InlineData("203.0.113.20", true, "192.168.0.10")]
    [InlineData("::ffff:203.0.113.20", true, "192.168.0.10")]
    public async Task OnlyTrustedProxiesCanSupplyForwardedAddress(string peer, bool trusted, string expected)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse(peer);
        context.Request.Headers["X-Forwarded-For"] = "192.168.0.10";
        var options = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor, ForwardLimit = 1 };
        if (trusted) options.KnownProxies.Add(IPAddress.Parse(peer));
        var middleware = new ForwardedHeadersMiddleware(_ => Task.CompletedTask, NullLoggerFactory.Instance, Options.Create(options));
        await middleware.Invoke(context);
        Assert.Equal(expected, UserIpBinding.GetClientIp(context));
    }

    [Fact]
    public void ChangingBindingDisconnectsOnlyDisallowedUserConnections()
    {
        var registry = new UserIpConnections();
        var disconnected = new List<string>();
        registry.Add("allowed", "user", "192.168.0.10", () => disconnected.Add("allowed"));
        registry.Add("blocked", "user", "192.168.0.11", () => disconnected.Add("blocked"));
        registry.Add("other", "other-user", "192.168.0.11", () => disconnected.Add("other"));
        registry.DisconnectDisallowed("user", "192.168.0.10");
        Assert.Equal(new[] { "blocked" }, disconnected);
        registry.DisconnectDisallowed("user", null);
        Assert.Single(disconnected);
    }
}
