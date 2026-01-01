using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Review Period DTOs
    public class ReviewPeriodDto
    {
        public int Id { get; set; }
        public string PeriodName { get; set; } = string.Empty;
        public ReviewPeriodType PeriodType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ReviewDueDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateReviewPeriodDto
    {
        public string PeriodName { get; set; } = string.Empty;
        public ReviewPeriodType PeriodType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ReviewDueDate { get; set; }
    }

    public class UpdateReviewPeriodDto
    {
        public string? PeriodName { get; set; }
        public ReviewPeriodType? PeriodType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ReviewDueDate { get; set; }
        public bool? IsActive { get; set; }
    }

    // Performance Review DTOs
    public class PerformanceReviewDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int ReviewPeriodId { get; set; }
        public string? PeriodName { get; set; }
        public int ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public PerformanceRating OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string Strengths { get; set; } = string.Empty;
        public string AreasForImprovement { get; set; } = string.Empty;
        public string DevelopmentPlan { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
        public DateTime? EmployeeAckDate { get; set; }
        public string? EmployeeComments { get; set; }
        public bool IsCompleted { get; set; } = false;
        public ICollection<PerformanceKPIDto> KPIs { get; set; } = new List<PerformanceKPIDto>();
        public ICollection<PerformanceGoalDto> Goals { get; set; } = new List<PerformanceGoalDto>();
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePerformanceReviewDto
    {
        public int EmployeeId { get; set; }
        public int ReviewPeriodId { get; set; }
        public int ReviewerId { get; set; }
        public PerformanceRating OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string Strengths { get; set; } = string.Empty;
        public string AreasForImprovement { get; set; } = string.Empty;
        public string DevelopmentPlan { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
        public ICollection<CreatePerformanceKPIDto> KPIs { get; set; } = new List<CreatePerformanceKPIDto>();
        public ICollection<CreatePerformanceGoalDto> Goals { get; set; } = new List<CreatePerformanceGoalDto>();
    }

    public class UpdatePerformanceReviewDto
    {
        public PerformanceRating? OverallRating { get; set; }
        public string? Comments { get; set; }
        public string? Strengths { get; set; }
        public string? AreasForImprovement { get; set; }
        public string? DevelopmentPlan { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? EmployeeComments { get; set; }
        public bool? IsCompleted { get; set; }
    }

    public class CompleteReviewDto
    {
        public PerformanceRating OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string Strengths { get; set; } = string.Empty;
        public string AreasForImprovement { get; set; } = string.Empty;
        public string DevelopmentPlan { get; set; } = string.Empty;
    }

    // Performance KPI DTOs
    public class PerformanceKPIDto
    {
        public int Id { get; set; }
        public int PerformanceReviewId { get; set; }
        public string KPIName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public string Unit { get; set; } = string.Empty;
        public PerformanceRating Rating { get; set; }
        public decimal Weight { get; set; }
        public decimal AchievementRate { get; set; }
        public decimal WeightedScore { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePerformanceKPIDto
    {
        public string KPIName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public string Unit { get; set; } = string.Empty;
        public PerformanceRating Rating { get; set; }
        public decimal Weight { get; set; }
    }

    public class UpdatePerformanceKPIDto
    {
        public string? KPIName { get; set; }
        public string? Description { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public string? Unit { get; set; }
        public PerformanceRating? Rating { get; set; }
        public decimal? Weight { get; set; }
    }

    // Performance Goal DTOs
    public class PerformanceGoalDto
    {
        public int Id { get; set; }
        public int PerformanceReviewId { get; set; }
        public string GoalTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime TargetCompletionDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public string Status { get; set; } = "In Progress";
        public string? ProgressNotes { get; set; }
        public decimal ProgressPercentage { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePerformanceGoalDto
    {
        public string GoalTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime TargetCompletionDate { get; set; }
        public string? ProgressNotes { get; set; }
        public decimal ProgressPercentage { get; set; } = 0;
    }

    public class UpdatePerformanceGoalDto
    {
        public string? GoalTitle { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public DateTime? TargetCompletionDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
        public bool? IsCompleted { get; set; }
        public string? Status { get; set; }
        public string? ProgressNotes { get; set; }
        public decimal? ProgressPercentage { get; set; }
    }

    // Summary DTOs
    public class ReviewPeriodSummaryDto
    {
        public int PeriodId { get; set; }
        public string? PeriodName { get; set; }
        public int TotalReviews { get; set; }
        public int CompletedReviews { get; set; }
        public decimal CompletionRate => TotalReviews > 0 ? (decimal)CompletedReviews / TotalReviews * 100 : 0;
        public decimal AverageRating { get; set; }
        public Dictionary<PerformanceRating, int> ReviewsByRating { get; set; } = new Dictionary<PerformanceRating, int>();
        public Dictionary<string, int> ReviewsByCategory { get; set; } = new Dictionary<string, int>();
    }

    public class EmployeePerformanceSummaryDto
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int TotalReviews { get; set; }
        public decimal AverageRating { get; set; }
        public PerformanceRating LastRating { get; set; }
        public DateTime? LastReviewDate { get; set; }
        public List<PerformanceTrendDto> RatingTrend { get; set; } = new List<PerformanceTrendDto>();
        public List<string> KeyStrengths { get; set; } = new List<string>();
        public List<string> AreasForImprovement { get; set; } = new List<string>();
    }

    public class PerformanceTrendDto
    {
        public DateTime ReviewDate { get; set; }
        public PerformanceRating Rating { get; set; }
        public string PeriodName { get; set; } = string.Empty;
    }
}
