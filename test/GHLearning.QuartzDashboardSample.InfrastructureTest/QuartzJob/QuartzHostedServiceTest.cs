using System.Collections.Specialized;
using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob;
using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Quartz;
using Quartz.Impl;
using QuartzHostedService = GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob.QuartzHostedService;

namespace GHLearning.QuartzDashboardSample.InfrastructureTest.QuartzJob;

/// <summary>
/// Runs a real scheduler that keeps its jobs in memory, so no job store or database is contacted.
/// </summary>
public sealed class QuartzHostedServiceTest : IAsyncLifetime
{
	// Far enough away that only TriggerJobAsync ever starts a job.
	private const string NeverFires = "0 0 0 1 1 ? 2099";

	private readonly BlockingJob _job = new();
	private readonly ServiceProvider _provider;
	private readonly QuartzHostedService _sut;

	public QuartzHostedServiceTest()
	{
		_provider = new ServiceCollection().AddSingleton(_job).BuildServiceProvider();
		var jobListener = Substitute.For<IJobListener>();
		jobListener.Name.Returns("listener");
		_sut = new QuartzHostedService(
			NullLogger<QuartzHostedService>.Instance,
			new StdSchedulerFactory(new NameValueCollection
			{
				["quartz.scheduler.instanceName"] = Guid.NewGuid().ToString(),
				["quartz.jobStore.type"] = "Quartz.Simpl.RAMJobStore, Quartz",
				["quartz.threadPool.maxConcurrency"] = "2"
			}),
			new QuartzJobFactory(_provider),
			[
				new JobCreation("second", "second job", typeof(BlockingJob), NeverFires, "never"),
				new JobCreation("first", "first job", typeof(BlockingJob), NeverFires, "never")
			],
			jobListener,
			Substitute.For<ISchedulerListener>(),
			TimeProvider.System);
	}

	public Task InitializeAsync() => Task.CompletedTask;

	public async Task DisposeAsync()
	{
		await _sut.StopAsync(CancellationToken.None).ConfigureAwait(false);
		await _provider.DisposeAsync().ConfigureAwait(false);
	}

	[Fact]
	public async Task BeforeStart_NothingIsScheduledAndCommandsAreIgnored()
	{
		await _sut.TriggerJobAsync("first");
		await _sut.InterruptJobAsync("first");
		await _sut.StopAsync(CancellationToken.None);

		Assert.Null(_sut.Scheduler);
		Assert.Empty(await _sut.GetJobSchedules());
	}

	[Fact]
	public async Task StartAsync_SchedulesEveryJobOrderedByName()
	{
		await _sut.StartAsync(CancellationToken.None);

		var jobs = (await _sut.GetJobSchedules()).ToArray();

		Assert.True(_sut.Scheduler!.IsStarted);
		Assert.Equal(["first", "second"], jobs.Select(x => x.JobName));
		Assert.All(jobs, job =>
		{
			Assert.Equal(typeof(BlockingJob), job.JobType);
			Assert.Equal(nameof(BlockingJob), job.JobDesc);
			Assert.Equal(NeverFires, job.JobCronExpression);
			Assert.Equal("never", job.JobCronExpressionDes);
			Assert.Equal(JobStatus.Scheduled, job.JobStatus);
			Assert.NotNull(job.StartTime);
			Assert.Null(job.EndTime);
			Assert.Null(job.PreviousFireTime);
			Assert.Equal(2099, job.NextFireTime!.Value.AddDays(1).Year);
		});
	}

	[Fact]
	public async Task StartAsync_WhenAlreadyRunning_KeepsTheScheduler()
	{
		await _sut.StartAsync(CancellationToken.None);
		var scheduler = _sut.Scheduler;

		await _sut.StartAsync(CancellationToken.None);

		Assert.Same(scheduler, _sut.Scheduler);
	}

	[Fact]
	public async Task TriggerAndInterrupt_ControlTheRunningJob()
	{
		await _sut.StartAsync(CancellationToken.None);

		await _sut.TriggerJobAsync("first");
		await _job.Started.Task.WaitAsync(TimeSpan.FromSeconds(10));
		var running = (await _sut.GetJobSchedules()).Single(x => x.JobName == "first");
		await _sut.InterruptJobAsync("second");
		Assert.False(_job.Interrupted.Task.IsCompleted);
		await _sut.InterruptJobAsync("first");
		await _job.Interrupted.Task.WaitAsync(TimeSpan.FromSeconds(10));

		Assert.Equal(JobStatus.Running, running.JobStatus);
	}

	[Fact]
	public async Task StopAsync_ReportsEveryJobAsStopped()
	{
		await _sut.StartAsync(CancellationToken.None);

		await _sut.StopAsync(CancellationToken.None);

		var jobs = (await _sut.GetJobSchedules()).ToArray();
		Assert.Equal(["first", "second"], jobs.Select(x => x.JobName));
		Assert.Equal(["first job", "second job"], jobs.Select(x => x.JobDesc));
		Assert.All(jobs, job => Assert.Equal(JobStatus.Stopped, job.JobStatus));
	}

	public sealed class BlockingJob : IJob
	{
		public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

		public TaskCompletionSource Interrupted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

		public async Task Execute(IJobExecutionContext context)
		{
			Started.TrySetResult();
			try
			{
				await Task.Delay(Timeout.Infinite, context.CancellationToken).ConfigureAwait(false);
			}
			catch (OperationCanceledException)
			{
				Interrupted.TrySetResult();
			}
		}
	}
}
