using PtWorker.Scheduling;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorks.Tests.Scheduling
{
    public class ExtractionSchedulerTests
    {
        [Fact]
        public void FirstExtraction_ShouldRunImmediately()
        {
            // Arrange
            var scheduler = new ExtractionScheduler(5);
            var nextExecution = TimeSpan.Zero;
            var elapsed = TimeSpan.Zero;

            // Act
            var delay = scheduler.GetRemainingDelay(nextExecution, elapsed);

            // Assert
            Assert.Equal(TimeSpan.Zero, delay);
        }

        [Theory]
        [InlineData(5, 0, 5)]
        [InlineData(5, 2, 3)]
        [InlineData(5, 4, 1)]
        [InlineData(5, 5, 0)]
        public void NextExtraction_ShouldRespectInterval(int nextExecutionMinutes, int elapsedMinutes, int expectedDelayMinutes)
        {
            // Arrange
            var scheduler = new ExtractionScheduler(5);

            var nextExecution =
                TimeSpan.FromMinutes(nextExecutionMinutes);

            var elapsed =
                TimeSpan.FromMinutes(elapsedMinutes);

            // Act
            var delay = scheduler.GetRemainingDelay(nextExecution, elapsed);

            // Assert
            Assert.Equal(TimeSpan.FromMinutes(expectedDelayMinutes), delay);
        }

        [Fact]
        public void DelayedExtraction_ShouldRunImmediately()
        {
            // Arrange
            var scheduler = new ExtractionScheduler(5);
            var nextExecution = TimeSpan.FromMinutes(5);
            var elapsed = TimeSpan.FromMinutes(12);

            // Act
            var delay = scheduler.GetRemainingDelay(nextExecution, elapsed);

            // Assert
            Assert.Equal(TimeSpan.Zero, delay);
        }

        [Fact]
        public void NextExecution_ShouldNotDependOnExtractionDuration()
        {
            // Arrange
            var scheduler = new ExtractionScheduler(5);
            var previousExecution = TimeSpan.FromMinutes(5);

            // Simulate an extraction that took 7 minutes.
            var elapsed = TimeSpan.FromMinutes(12);

            // Act
            var nextExecution = scheduler.GetNextExecution(previousExecution);
            var delay = scheduler.GetRemainingDelay(nextExecution, elapsed);

            // Assert
            Assert.Equal(TimeSpan.FromMinutes(10), nextExecution);
            Assert.Equal(TimeSpan.Zero, delay);
        }
    }
}
