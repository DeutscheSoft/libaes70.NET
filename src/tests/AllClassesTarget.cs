using System.Net;
using System.Net.Sockets;
using Xunit;

// All tests run against the same device, they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

/// <summary>
/// Address of a running instance of the all_classes example device from
/// libaes70. It is configured using the environment variable
/// AES70_TEST_DEVICE_ALL_CLASSES in the form host:port.
/// </summary>
public static class AllClassesTarget
{
    public const string VariableName = "AES70_TEST_DEVICE_ALL_CLASSES";

    private static readonly string Value = Environment.GetEnvironmentVariable(VariableName);

    public static bool IsAvailable
    {
        get { return !string.IsNullOrEmpty(Value); }
    }

    public static IPAddress Address
    {
        get
        {
            string host = Value.Substring(0, Value.LastIndexOf(':'));
            return Dns.GetHostAddresses(host, AddressFamily.InterNetwork)[0];
        }
    }

    public static int Port
    {
        get { return int.Parse(Value.Substring(Value.LastIndexOf(':') + 1)); }
    }
}

/// <summary>
/// A test which requires the all_classes device. It is skipped if no device
/// has been configured.
/// </summary>
public sealed class DeviceFactAttribute : FactAttribute
{
    public DeviceFactAttribute()
    {
        Timeout = 60 * 1000;

        if (!AllClassesTarget.IsAvailable)
            Skip = AllClassesTarget.VariableName + " is not set.";
    }
}

/// <summary>
/// Like <see cref="DeviceFactAttribute" /> for tests with parameters.
/// </summary>
public sealed class DeviceTheoryAttribute : TheoryAttribute
{
    public DeviceTheoryAttribute()
    {
        Timeout = 60 * 1000;

        if (!AllClassesTarget.IsAvailable)
            Skip = AllClassesTarget.VariableName + " is not set.";
    }
}
