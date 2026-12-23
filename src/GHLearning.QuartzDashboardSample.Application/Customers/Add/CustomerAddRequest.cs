using MediatR;

namespace GHLearning.QuartzDashboardSample.Application.Customers.Add;

public record CustomerAddRequest(
    string Name) : IRequest;