using GHLearning.QuartzDashboardSample.Core.Customers.Models;

namespace GHLearning.QuartzDashboardSample.Core.Customers;

public interface ICustomerRepository
{
	Task AddAsync(CustomerAddParameter parameter, CancellationToken cancellationToken = default);
}