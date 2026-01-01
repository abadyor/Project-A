using System;
using System.Collections.Generic;
using Xunit;
using AnasSert.Accounting.Application.Services;

namespace AnasSert.Accounting.Application.Tests
{
    public class GeneralJournalServiceTests
    {
        [Fact]
        public void ValidateBalance_ShouldPass_WhenBalanced()
        {
            var service = new GeneralJournalService(null, null, null, null, null, null, null, null, null, null);
            var entries = new List<(decimal Debit, decimal Credit)>
            {
                (100, 0),
                (0, 100)
            };
            Exception ex = Record.Exception(() => service.GetType().GetMethod("ValidateBalance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(service, new object[] { entries }));
            Assert.Null(ex);
        }

        [Fact]
        public void ValidateBalance_ShouldThrow_WhenNotBalanced()
        {
            var service = new GeneralJournalService(null, null, null, null, null, null, null, null, null, null);
            var entries = new List<(decimal Debit, decimal Credit)>
            {
                (100, 0),
                (0, 50)
            };
            var ex = Assert.ThrowsAny<Exception>(() => service.GetType().GetMethod("ValidateBalance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(service, new object[] { entries }));
            Assert.Contains("not balanced", ex.Message);
        }
    }
}
