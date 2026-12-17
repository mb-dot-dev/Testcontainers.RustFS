using System.Runtime.CompilerServices;
using Amazon;

namespace Testcontainers.RustFS;

internal static class AwsRegionPin
{
    // The test clients set only ServiceURL, so the SDK would otherwise take its region from the developer's
    // AWS_REGION or ~/.aws/config and send it as CreateBucket's LocationConstraint. Since rustfs 1.0.7 the server
    // rejects a constraint that differs from its own region (us-east-1 by default), so pin it for every test.
    [ModuleInitializer]
    internal static void Pin() => AWSConfigs.AWSRegion = "us-east-1";
}
