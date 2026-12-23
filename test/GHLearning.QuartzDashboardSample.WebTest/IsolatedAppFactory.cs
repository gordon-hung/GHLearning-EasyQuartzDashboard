using System.Collections.Specialized;
using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Web.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using Quartz.Impl;

namespace GHLearning.QuartzDashboardSample.WebTest;

/// <summary>
/// Hosts the real startup pipeline in memory. Addresses point at unresolvable hosts and everything that would leave
/// the process is replaced or removed.
/// </summary>
public sealed class IsolatedAppFactory(ICustomerRepository customerRepository) : WebApplicationFactory<HomeController>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.UseSetting("OtlpEndpointUrl", "http://otlp.invalid:4317/")
			.UseSetting("ConnectionStrings:MongoDb", "mongodb://mongodb.invalid:27017")
			.ConfigureTestServices(services =>
			{
				// Background services that would open connections: the OpenTelemetry exporters.
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name is { } name && (name.StartsWith("OpenTelemetry", StringComparison.Ordinal)))
					.ToArray())
				{
					services.Remove(descriptor);
				}

				services.AddSingleton(customerRepository);
				// Jobs stay in memory; the unique name keeps schedulers of parallel hosts apart.
				services.AddSingleton<ISchedulerFactory>(new StdSchedulerFactory(new NameValueCollection
				{
					["quartz.scheduler.instanceName"] = Guid.NewGuid().ToString(),
					["quartz.jobStore.type"] = "Quartz.Simpl.RAMJobStore, Quartz"
				}));
			});
}
