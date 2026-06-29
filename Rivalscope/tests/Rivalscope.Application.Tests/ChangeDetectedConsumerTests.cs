using MassTransit;
using Moq;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Infrastructure.Adapters;

namespace Rivalscope.Application.Tests;

public class ChangeDetectedConsumerTests
{
    private readonly Mock<SlackAlertAdapter> _slack = new(MockBehavior.Strict, new HttpClient());
    private readonly Mock<EmailAlertAdapter> _email = new(MockBehavior.Strict);

    [Fact]
    public async Task Consume_DoesNotThrow()
    {
        var consumer = new ChangeDetectedConsumer(_slack.Object, _email.Object);
        var context = Mock.Of<ConsumeContext<ChangeDetectedIntegrationEvent>>(ctx =>
            ctx.Message == new ChangeDetectedIntegrationEvent(
                Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
                Guid.NewGuid(), Guid.NewGuid(),
                "Price increased", 0.85, DateTime.UtcNow));

        var ex = await Record.ExceptionAsync(() => consumer.Consume(context));
        Assert.Null(ex);
    }
}
