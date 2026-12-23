using GHLearning.QuartzDashboardSample.Infrastructure;

namespace GHLearning.QuartzDashboardSample.InfrastructureTest;

public class SequentialGuidGeneratorTest
{
	[Fact]
	public void NewId()
	{
		var sut = new SequentialGuidGenerator();

		var actual = sut.NewId();

		Assert.NotNull(actual);
	}
}