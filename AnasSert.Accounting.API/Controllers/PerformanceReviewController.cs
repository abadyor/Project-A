using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PerformanceReviewController : BaseController<PerformanceReview, PerformanceReviewDto, CreatePerformanceReviewDto, UpdatePerformanceReviewDto>
    {
        private readonly IGenericService<PerformanceReview, PerformanceReviewDto, CreatePerformanceReviewDto, UpdatePerformanceReviewDto> _reviewService;
        private readonly IGenericService<ReviewPeriod, ReviewPeriodDto, CreateReviewPeriodDto, UpdateReviewPeriodDto> _periodService;

        public PerformanceReviewController(
            IGenericService<PerformanceReview, PerformanceReviewDto, CreatePerformanceReviewDto, UpdatePerformanceReviewDto> reviewService,
            IGenericService<ReviewPeriod, ReviewPeriodDto, CreateReviewPeriodDto, UpdateReviewPeriodDto> periodService)
            : base(reviewService)
        {
            _reviewService = reviewService;
            _periodService = periodService;
        }

        [HttpGet("periods")]
        public async Task<ActionResult<IReadOnlyList<ReviewPeriodDto>>> GetReviewPeriods()
        {
            try
            {
                var periods = await _periodService.GetAllAsync();
                return Ok(periods);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("periods")]
        public async Task<ActionResult<ReviewPeriodDto>> CreateReviewPeriod(CreateReviewPeriodDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _periodService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetReviewPeriods), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IReadOnlyList<PerformanceReviewDto>>> GetEmployeeReviews(int employeeId)
        {
            try
            {
                var reviews = await _reviewService.GetAllAsync();
                var employeeReviews = reviews.Where(r => r.EmployeeId == employeeId).ToList();
                return Ok(employeeReviews);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("reviewer/{reviewerId}")]
        public async Task<ActionResult<IReadOnlyList<PerformanceReviewDto>>> GetReviewsByReviewer(int reviewerId)
        {
            try
            {
                var reviews = await _reviewService.GetAllAsync();
                var reviewerReviews = reviews.Where(r => r.ReviewerId == reviewerId).ToList();
                return Ok(reviewerReviews);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{reviewId}/complete")]
        public async Task<ActionResult<PerformanceReviewDto>> CompleteReview(int reviewId, [FromBody] CompleteReviewDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdatePerformanceReviewDto
                {
                    OverallRating = dto.OverallRating,
                    Comments = dto.Comments,
                    Strengths = dto.Strengths,
                    AreasForImprovement = dto.AreasForImprovement,
                    DevelopmentPlan = dto.DevelopmentPlan,
                    IsCompleted = true
                };

                await _reviewService.UpdateAsync(reviewId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{reviewId}/employee-acknowledge")]
        public async Task<ActionResult<PerformanceReviewDto>> EmployeeAcknowledge(int reviewId, [FromBody] EmployeeAcknowledgeDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdatePerformanceReviewDto
                {
                    EmployeeComments = dto.EmployeeComments
                };

                await _reviewService.UpdateAsync(reviewId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("period/{periodId}/summary")]
        public async Task<ActionResult<ReviewPeriodSummaryDto>> GetPeriodSummary(int periodId)
        {
            try
            {
                var reviews = await _reviewService.GetAllAsync();
                var periodReviews = reviews.Where(r => r.ReviewPeriodId == periodId).ToList();

                var summary = new ReviewPeriodSummaryDto
                {
                    PeriodId = periodId,
                    TotalReviews = periodReviews.Count,
                    CompletedReviews = periodReviews.Count(r => r.IsCompleted),
                    AverageRating = (decimal)periodReviews.Where(r => r.IsCompleted).Average(r => (int)r.OverallRating),
                    ReviewsByRating = periodReviews.Where(r => r.IsCompleted)
                        .GroupBy(r => r.OverallRating)
                        .ToDictionary(g => g.Key, g => g.Count())
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
