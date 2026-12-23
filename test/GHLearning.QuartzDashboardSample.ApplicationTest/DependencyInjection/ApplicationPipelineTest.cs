using System.Diagnostics;
using GHLearning.QuartzDashboardSample.Application.Customers.Add;
using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Core.Customers.Models;
using GHLearning.QuartzDashboardSample.SharedKernel;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace GHLearning.QuartzDashboardSample.ApplicationTest.DependencyInjection;

public class ApplicationPipelineTest
{
	private readonly ICustomerRepository _repository = Substitute.For<ICustomerRepository>();
	private readonly ActivitySource _activitySource = new($"{nameof(ApplicationPipelineTest)}.{Guid.NewGuid()}");

	private ServiceProvider CreateProvider() => new ServiceCollection()
		.AddLogging()
		.AddSingleton(TimeProvider.System)
		.AddSingleton(Substitute.For<ISequentialGuidGenerator>())
		.AddSingleton(_repository)
		.AddSingleton(_activitySource)
		.AddApplication()
		.BuildServiceProvider();

	[Fact]
	public async Task Send_RunsTheHandlerInsideATracedActivity()
	{
		var activities = new List<Activity>();
		using var listener = new ActivityListener
		{
			ShouldListenTo = source => source.Name == _activitySource.Name,
			Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
			ActivityStopped = activities.Add
		};
		ActivitySource.AddActivityListener(listener);
		await using var provider = CreateProvider();

		await provider.GetRequiredService<IMediator>().Send(new CustomerAddRequest("name"));

		await _repository.Received(1).AddAsync(Arg.Is<CustomerAddParameter>(x => x.Name == "name"), Arg.Any<CancellationToken>());
		var activity = Assert.Single(activities);
		Assert.Equal(nameof(CustomerAddRequest), activity.GetTagItem("TRequest"));
	}

	[Fact]
	public async Task Send_RethrowsHandlerErrors()
	{
		_repository.AddAsync(Arg.Any<CustomerAddParameter>(), Arg.Any<CancellationToken>())
			.ThrowsAsync(new InvalidOperationException("boom"));
		await using var provider = CreateProvider();

		var exception = await Assert.ThrowsAsync<InvalidOperationException>(
			() => provider.GetRequiredService<IMediator>().Send(new CustomerAddRequest("name")));

		Assert.Equal("boom", exception.Message);
	}
}
