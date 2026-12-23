using GHLearning.QuartzDashboardSample.Core.Customers;
using GHLearning.QuartzDashboardSample.Core.Customers.Models;
using GHLearning.QuartzDashboardSample.Infrastructure.Entities;

namespace GHLearning.QuartzDashboardSample.Infrastructure.Customers;

internal class CustomerRepository(
	EasyDbContext context,
	TimeProvider timeProvider) : ICustomerRepository
{
	public async Task AddAsync(CustomerAddParameter parameter, CancellationToken cancellationToken = default)
	{
		var entity = new Entities.Models.Customer
		{
			Name = parameter.Name,
			Order = parameter.Order,
			CreatedAt = timeProvider.GetUtcNow()
		};

		await context.Customers.AddAsync(entity, cancellationToken).ConfigureAwait(false);
		await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
}