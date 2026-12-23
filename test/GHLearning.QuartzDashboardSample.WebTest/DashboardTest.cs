using System.Net;
using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Core.Customers.Models;
using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob.Models;
using GHLearning.QuartzDashboardSample.Web.Hubs;
using GHLearning.QuartzDashboardSample.Web.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.QuartzDashboardSample.WebTest;

/// <summary>
/// Runs the dashboard with its real in-memory scheduler and a substitute customer repository.
/// </summary>
public sealed class DashboardTest : IDisposable
{
	private static readonly TimeSpan _Timeout = TimeSpan.FromSeconds(20);

	private readonly TaskCompletionSource _jobRan = new(TaskCreationOptions.RunContinuationsAsynchronously);
	private readonly ICustomerRepository _repository = Substitute.For<ICustomerRepository>();
	private readonly ISingleClientProxy _caller = Substitute.For<ISingleClientProxy>();
	private readonly IHubCallerClients _clients = Substitute.For<IHubCallerClients>();
	private readonly IsolatedAppFactory _factory;
	private readonly HttpClient _client;
	private readonly SchedulerHub _hub;

	public DashboardTest()
	{
		_repository
			.When(x => x.AddAsync(Arg.Is<CustomerAddParameter>(p => p.Name == "111"), Arg.Any<CancellationToken>()))
			.Do(_ => _jobRan.TrySetResult());
		_clients.Caller.Returns(_caller);
		_factory = new IsolatedAppFactory(_repository);
		_client = _factory.CreateClient();
		_hub = _factory.Services.GetRequiredService<SchedulerHub>();
		_hub.Clients = _clients;
	}

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	private async Task<List<JobInfoViewModel>> GetJobsAsync()
	{
		List<JobInfoViewModel>? jobs = null;
		_caller
			.When(x => x.SendCoreAsync("ReceiveJobStatus", Arg.Any<object?[]>(), Arg.Any<CancellationToken>()))
			.Do(call => jobs = (List<JobInfoViewModel>)call.Arg<object?[]>()[0]!);
		await _hub.RequestJobStatus().ConfigureAwait(true);
		return jobs!;
	}

	[Theory]
	[InlineData("/", "Scheduler Dashboard")]
	[InlineData("/Home/Privacy", "Privacy")]
	[InlineData("/Home/Error", "Request ID")]
	public async Task Pages_AreRendered(string path, string expected)
		=> Assert.Contains(expected, await _client.GetStringAsync(path));

	[Theory]
	[InlineData("/live")]
	[InlineData("/healthz")]
	public async Task HealthEndpoints_AreHealthy(string path)
	{
		using var response = await _client.GetAsync(path);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task Hub_ReportsTheRegisteredJobs()
	{
		var jobs = await GetJobsAsync();

		Assert.Equal(["111", "222", "333"], jobs.Select(x => x.JobName));
		Assert.All(jobs, job =>
		{
			Assert.EndsWith("CronJobHandler", job.JobType);
			Assert.NotNull(job.NextFireTime);
			Assert.NotEmpty(job.JobStatusName);
		});
	}

	[Fact]
	public async Task Hub_TriggersAndInterruptsAJob()
	{
		await _hub.TriggerJob("111");
		await _jobRan.Task.WaitAsync(_Timeout);
		Assert.Equal(JobStatus.Running, (await GetJobsAsync()).Single(x => x.JobName == "111").JobStatus);

		await _hub.InterruptJob("111");

		// The job would otherwise wait five seconds before it completes.
		using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(4));
		while ((await GetJobsAsync()).Single(x => x.JobName == "111").JobStatus == JobStatus.Running)
		{
			await Task.Delay(50, cancellation.Token);
		}

		await _clients.All.Received().SendCoreAsync("JobStatusChange", Arg.Any<object?[]>(), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task Hub_StopsAndRestartsTheScheduler()
	{
		await _hub.StopScheduler();
		Assert.All(await GetJobsAsync(), job => Assert.Equal(JobStatus.Stopped, job.JobStatus));

		await _hub.StartScheduler();

		Assert.All(await GetJobsAsync(), job => Assert.NotEqual(JobStatus.Stopped, job.JobStatus));
	}

	[Fact]
	public async Task Hub_TracksConnectionsInAGroup()
	{
		var context = Substitute.For<HubCallerContext>();
		context.ConnectionId.Returns("connection");
		var groups = Substitute.For<IGroupManager>();
		_hub.Context = context;
		_hub.Groups = groups;

		await _hub.OnConnectedAsync();
		await _hub.OnDisconnectedAsync(null);

		await groups.Received(1).AddToGroupAsync("connection", "SignalR Users", Arg.Any<CancellationToken>());
		await groups.Received(1).RemoveFromGroupAsync("connection", "SignalR Users", Arg.Any<CancellationToken>());
	}
}
