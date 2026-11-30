namespace AIEnvironmentalTracker.Domain.Models;

public class RecommendationEngine
{
    private const decimal HighEnergyThreshold = 10m;
    private const decimal HighWaterThreshold = 5m;
    private const decimal HighCo2Threshold = 2m;

    public int RecommendationId { get; set; }
    public string AdviceText { get; set; } = string.Empty;
    public string TargetMetric { get; set; } = string.Empty;

    public IReadOnlyList<RecommendationEngine> FetchRecommendations(CarbonFootprintReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var recommendations = new List<RecommendationEngine>();

        if (report.TotalEnergyUsage >= HighEnergyThreshold)
        {
            recommendations.Add(CreateRecommendation(
                recommendationId: 1,
                adviceText: "Send fewer long queries and combine prompts to use energy more efficiently.",
                targetMetric: "Energy"));
        }

        if (report.TotalWaterUsage >= HighWaterThreshold)
        {
            recommendations.Add(CreateRecommendation(
                recommendationId: 2,
                adviceText: "Use a lighter model for simple tasks to lower data-centre water use.",
                targetMetric: "Water"));
        }

        if (report.TotalCO2Emission >= HighCo2Threshold)
        {
            recommendations.Add(CreateRecommendation(
                recommendationId: 3,
                adviceText: "Choose a model with a smaller carbon footprint for routine work and repeated automation.",
                targetMetric: "CO2"));
        }

        if (recommendations.Count == 0)
        {
            recommendations.Add(CreateRecommendation(
                recommendationId: 4,
                adviceText: "Your AI use is already fairly efficient. Keep choosing the model that fits each task.",
                targetMetric: "General"));
        }

        return recommendations;
    }

    private static RecommendationEngine CreateRecommendation(int recommendationId, string adviceText, string targetMetric)
    {
        return new RecommendationEngine
        {
            RecommendationId = recommendationId,
            AdviceText = adviceText,
            TargetMetric = targetMetric
        };
    }
}
