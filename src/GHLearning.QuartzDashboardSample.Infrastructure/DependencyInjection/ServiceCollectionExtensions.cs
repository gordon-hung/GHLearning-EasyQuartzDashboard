using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Infrastructure;
using GHLearning.QuartzDashboardSample.Infrastructure.Customers;
using GHLearning.QuartzDashboardSample.Infrastructure.Entities;
using GHLearning.QuartzDashboardSample.Infrastructure.QuartzJob;
using GHLearning.QuartzDashboardSample.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructure(
		this IServiceCollection services,
		Action<IServiceProvider, DbContextOptionsBuilder> DbContextOptions)
		=> services
		.AddDbContext<EasyDbContext>(DbContextOptions)
		.AddSingleton<ISequentialGuidGenerator, SequentialGuidGenerator>()
		.AddTransient<ICustomerRepository, CustomerRepository>()
		.AddQuartzInfrastructure();

	private static IServiceCollection AddQuartzInfrastructure(
		this IServiceCollection services)
		=> services.AddSingleton<IJobFactory, QuartzJobFactory>()
		.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
}