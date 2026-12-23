using GHLearning.QuartzDashboardSample.SharedKernel;

namespace GHLearning.QuartzDashboardSample.Infrastructure;

internal sealed class SequentialGuidGenerator : ISequentialGuidGenerator
{
	public Guid NewId() => SequentialGuid.GuidV7.NewGuid();
}