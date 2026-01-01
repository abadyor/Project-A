using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ReviewPeriodType
    {
        Monthly,
        Quarterly,
        SemiAnnual,
        Annual
    }

    public enum PerformanceRating
    {
        Unsatisfactory = 1,
        NeedsImprovement = 2,
        MeetsExpectations = 3,
        ExceedsExpectations = 4,
        Outstanding = 5
    }

    public class ReviewPeriod : BaseEntity
    {
        public string PeriodName { get; set; } = string.Empty;
        public ReviewPeriodType PeriodType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ReviewDueDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<PerformanceReview> Reviews { get; set; } = new List<PerformanceReview>();
    }

    public class PerformanceReview : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int ReviewPeriodId { get; set; }
        public ReviewPeriod? Period { get; set; }

        public int ReviewerId { get; set; }
        public Employee? Reviewer { get; set; }

        public PerformanceRating OverallRating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public string Strengths { get; set; } = string.Empty;
        public string AreasForImprovement { get; set; } = string.Empty;
        public string DevelopmentPlan { get; set; } = string.Empty;

        public DateTime ReviewDate { get; set; }
        public DateTime? EmployeeAckDate { get; set; }
        public string? EmployeeComments { get; set; }

        public bool IsCompleted { get; set; } = false;

        // Navigation properties
        public ICollection<PerformanceKPI> KPIs { get; set; } = new List<PerformanceKPI>();
        public ICollection<PerformanceGoal> Goals { get; set; } = new List<PerformanceGoal>();
    }

    public class PerformanceKPI : BaseEntity
    {
        public int PerformanceReviewId { get; set; }
        public PerformanceReview? Review { get; set; }

        public string KPIName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal TargetValue { get; set; }
        public decimal ActualValue { get; set; }
        public string Unit { get; set; } = string.Empty; // Percentage, Number, Currency, etc.

        public PerformanceRating Rating { get; set; }
        public decimal Weight { get; set; } // Percentage weight in overall score

        // Calculated properties
        public decimal AchievementRate => TargetValue > 0 ? (ActualValue / TargetValue) * 100 : 0;
        public decimal WeightedScore => ((int)Rating * Weight) / 100;
    }

    public class PerformanceGoal : BaseEntity
    {
        public int PerformanceReviewId { get; set; }
        public PerformanceReview? Review { get; set; }

        public string GoalTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Professional Development, Performance, etc.

        public DateTime TargetCompletionDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }

        public bool IsCompleted { get; set; } = false;
        public string Status { get; set; } = "In Progress"; // Not Started, In Progress, Completed, Cancelled

        public string? ProgressNotes { get; set; }
        public decimal ProgressPercentage { get; set; } = 0;
    }
}




