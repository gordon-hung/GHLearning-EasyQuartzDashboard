using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Core.Customers.Models;
using GHLearning.QuartzDashboardSample.SharedKernel;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GHLearning.QuartzDashboardSample.Application.Customers.Add;

internal class CustomerAddRequestHandler(
	ILogger<CustomerAddRequestHandler> logger,
	TimeProvider timeProvider,
	ISequentialGuidGenerator sequentialGuidGenerator,
	ICustomerRepository customerRepository) : IRequestHandler<CustomerAddRequest>
{
	public Task Handle(CustomerAddRequest request, CancellationToken cancellationToken)
	{
		logger.LogInformation("Time:{timeAt} - Activity:{activity}", timeProvider.GetUtcNow(), nameof(Handle));

		return customerRepository.AddAsync(
			parameter: new CustomerAddParameter(
				Name: request.Name,
				Order: sequentialGuidGenerator.NewId().ToString()),
			cancellationToken: cancellationToken);
	}
}