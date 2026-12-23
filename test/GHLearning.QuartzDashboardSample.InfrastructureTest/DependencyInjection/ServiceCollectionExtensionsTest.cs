using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Infrastructure;
using GHLearning.QuartzDashboardSample.Infrastructure.Customers;
using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob;
using GHLearning.QuartzDashboardSample.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;

namespace GHLearning.QuartzDashboardSample.InfrastructureTest.DependencyInjection;

public class ServiceCollectionExtensionsTest
{
	[Fact]
	public void AddInfrastructure_RegistersTheImplementations()
	{
		using var provider = new ServiceCollection()
			.AddSingleton(TimeProvider.System)
			.AddInfrastructure((_, options) => options.UseInMemoryDatabase(nameof(ServiceCollectionExtensionsTest)))
			.BuildServiceProvider();
		using var scope = provider.CreateScope();

		Assert.IsType<CustomerRepository>(scope.ServiceProvider.GetRequiredService<ICustomerRepository>());
		Assert.IsType<SequentialGuidGenerator>(provider.GetRequiredService<ISequentialGuidGenerator>());
		Assert.IsType<QuartzJobFactory>(provider.GetRequiredService<IJobFactory>());
		Assert.IsType<StdSchedulerFactory>(provider.GetRequiredService<ISchedulerFactory>());
	}
}
