using System.Text.Json;
using MassTransit;
using Microsoft.Extensions.Logging;
using Rivalscope.Application.Features.ChangeDetection;
using Rivalscope.Application.Ports;

namespace Rivalscope.Infrastructure.Adapters;

public class ChangeDetectedConsumer : IConsumer<ChangeDetectedIntegrationEvent>
{
    private readonly SlackAlertAdapter _slack;
    private readonly EmailAlertAdapter _email;
    private readonly IAlertConfigRepository _alertConfigRepo;
    private readonly ILogger<ChangeDetectedConsumer> _logger;

    public ChangeDetectedConsumer(SlackAlertAdapter slack, EmailAlertAdapter email,
        IAlertConfigRepository alertConfigRepo, ILogger<ChangeDetectedConsumer> logger)
    {
        _slack = slack;
        _email = email;
        _alertConfigRepo = alertConfigRepo;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ChangeDetectedIntegrationEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Consumed ChangeDetectedIntegrationEvent: {ChangeEventId}, score: {Score:P0}, team: {TeamId}",
            message.ChangeEventId, message.SignificanceScore, message.TeamId);
        _logger.LogTrace("Change diff summary: {DiffSummary}", message.DiffSummary);

        var alertText = $"[Rivalscope] Change detected: {message.DiffSummary} " +
                        $"(score: {message.SignificanceScore:P0})";

        var configs = await _alertConfigRepo.ListByTeamAsync(message.TeamId);
        _logger.LogDebug("Found {ConfigCount} alert configs for team {TeamId}", configs.Count, message.TeamId);

        var deliveryAttempts = 0;
        foreach (var config in configs)
        {
            if (!config.Enabled)
            {
                _logger.LogTrace("Skipping disabled config {ConfigId}", config.Id);
                continue;
            }
            if (config.MinSignificance > message.SignificanceScore)
            {
                _logger.LogTrace("Skipping config {ConfigId}: min significance {Min} > score {Score}",
                    config.Id, config.MinSignificance, message.SignificanceScore);
                continue;
            }

            var channels = ParseChannels(config.ChannelsJson);
            _logger.LogDebug("Config {ConfigId}: {ChannelCount} channels", config.Id, channels.Count);
            foreach (var channel in channels)
            {
                _logger.LogTrace("Attempting delivery via {ChannelType} to {Address}", channel.Type, channel.Address);
                switch (channel.Type)
                {
                    case "Slack" when !string.IsNullOrEmpty(channel.Address):
                        await _slack.SendAlertAsync(channel.Address, alertText);
                        break;

                    case "Email" when !string.IsNullOrEmpty(channel.Address):
                        await _email.SendAlertAsync(
                            channel.Address,
                            $"[Rivalscope] Change Alert — Score: {message.SignificanceScore:P0}",
                            alertText);
                        break;

                    default:
                        _logger.LogWarning("Unknown channel type: {ChannelType}", channel.Type);
                        continue;
                }
                deliveryAttempts++;
            }
        }

        _logger.LogInformation("ChangeDetectedIntegrationEvent {ChangeEventId} processed: {DeliveryAttempts} delivery attempts",
            message.ChangeEventId, deliveryAttempts);
    }

    private static List<AlertChannel> ParseChannels(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
            return new List<AlertChannel>();

        try
        {
            return JsonSerializer.Deserialize<List<AlertChannel>>(json)
                   ?? new List<AlertChannel>();
        }
        catch (Exception ex)
        {
            return new List<AlertChannel>();
        }
    }

    private record AlertChannel(string Type, string Address);
}
