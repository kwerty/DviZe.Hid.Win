using Kwerty.DviZe.Resilience;
using Kwerty.DviZe.Workers;
using System;

namespace Kwerty.DviZe.Hid.Win;

public sealed class HidOptions
{
    public bool InstallOnDemand { get; init; } = true;

    public OnDemandReleasePolicy OnDemandReleasePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = OnDemandReleasePolicy.Default;

    public RetryPolicy MetaDataRetryPolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    } = new(baseDelay: TimeSpan.FromSeconds(5), backoffType: RetryPolicyBackoffType.Exponential, maxDelay: TimeSpan.FromSeconds(30)); // 5s, 10s, 20s, 30s repeating.

    public static HidOptions Default { get; } = new();
}
