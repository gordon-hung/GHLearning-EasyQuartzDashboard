using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Quartz;
using Quartz.Impl.Triggers;
using Quartz.Spi;

namespace GHLearning.QuartzDashboardSample.InfrastructureTest.QuartzJob;

public class QuartzJobFactoryTest
{
	[Fact]
	public void NewJob_ResolvesTheJobFromTheContainer()
	{
		var job = new DisposableJob();
		using var provider = new ServiceCollection().AddSingleton(job).BuildServiceProvider();
		var bundle = new TriggerFiredBundle(
			JobBuilder.Create<DisposableJob>().WithIdentity("job").Build(),
			new SimpleTriggerImpl("trigger"),
			null,
			false,
			DateTimeOffset.UtcNow,
			null,
			null,
			null);

		var actual = new QuartzJobFactory(provider).NewJob(bundle, Substitute.For<IScheduler>());

		Assert.Same(job, actual);
	}

	[Fact]
	public void ReturnJob_DisposesDisposableJobs()
	{
		var job = new DisposableJob();
		var sut = new QuartzJobFactory(Substitute.For<IServiceProvider>());

		sut.ReturnJob(job);
		sut.ReturnJob(Substitute.For<IJob>());

		Assert.True(job.IsDisposed);
	}

	private sealed class DisposableJob : IJob, IDisposable
	{
		public bool IsDisposed { get; private set; }

		public Task Execute(IJobExecutionContext context) => Task.CompletedTask;

		public void Dispose() => IsDisposed = true;
	}
}
