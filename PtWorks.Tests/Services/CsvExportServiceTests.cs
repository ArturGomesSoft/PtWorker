using Microsoft.Extensions.Options;
using PtWorker.Models;
using PtWorker.Services;
using PtWorker.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace PtWorks.Tests.Services
{
    public class CsvExportServiceTests
    {

        [Fact]
        public async Task Export_ShouldCreateCsvFile()
        {
            // Arrange
            var outputFolder = Path.Combine(Path.GetTempPath(), "PtWorkerTests", Guid.NewGuid().ToString());

            var settings = Options.Create(new WorkerSettings
            {
                OutputFolder = outputFolder,
                IntervalMinutes = 1
            });

            var exporter = new CsvExportService(settings);

            var positions = new[]
            {
                new AggregatedPosition
                {
                    Period = 1,
                    LocalTime = "23:00",
                    Volume = 100
                }
            };

            try
            {
                // Act
                var filePath = await exporter.ExportAsync(positions);

                // Assert
                Assert.True(File.Exists(filePath));
                Assert.Equal(outputFolder, Path.GetDirectoryName(filePath));
            }
            finally
            {
                // Cleanup
                if (Directory.Exists(outputFolder))
                {
                    Directory.Delete(outputFolder, recursive: true);
                }
            }
        }

        [Theory]
        [InlineData(1234.567, "1234.57")]
        [InlineData(-250.5, "-250.50")]
        [InlineData(100, "100.00")]
        [InlineData(0, "0.00")]
        public async Task Export_ShouldFormatVolumesCorrectly(double volume, string expectedVolume)
        {
            // Arrange
            var outputFolder = Path.Combine(Path.GetTempPath(), "PtWorkerTests", Guid.NewGuid().ToString());

            var settings = Options.Create(new WorkerSettings
            {
                OutputFolder = outputFolder,
                IntervalMinutes = 1
            });

            var exporter = new CsvExportService(settings);

            var positions = new[]
            {
                new AggregatedPosition
                {
                    Period = 1,
                    LocalTime = "23:00",
                    Volume = volume
                }
            };

            try
            {
                // Act
                var filePath = await exporter.ExportAsync(positions);
                var lines = await File.ReadAllLinesAsync(filePath);

                // Assert
                Assert.Equal(2, lines.Length);
                Assert.Equal("Local Time,Volume", lines[0]);
                Assert.Equal($"23:00,{expectedVolume}", lines[1]);
            }
            finally
            {
                // Cleanup
                if (Directory.Exists(outputFolder))
                {
                    Directory.Delete(outputFolder, recursive: true);
                }
            }
        }


        [Fact]
        public async Task Export_NoPositions_ShouldWriteHeaderOnly()
        {
            // Arrange
            var outputFolder = Path.Combine(Path.GetTempPath(), "PtWorkerTests", Guid.NewGuid().ToString());

            var settings = Options.Create(new WorkerSettings
            {
                OutputFolder = outputFolder,
                IntervalMinutes = 1
            });

            var exporter = new CsvExportService(settings);

            var positions = Array.Empty<AggregatedPosition>();

            try
            {
                // Act
                var filePath = await exporter.ExportAsync(positions);
                var lines = await File.ReadAllLinesAsync(filePath);

                // Assert
                Assert.Single(lines);
                Assert.Equal("Local Time,Volume", lines[0]);
            }
            finally
            {
                // Cleanup
                if (Directory.Exists(outputFolder))
                {
                    Directory.Delete(outputFolder, recursive: true);
                }
            }
        }

        [Fact]
        public async Task Export_ShouldGenerateCorrectFileName()
        {
            // Arrange
            var outputFolder = Path.Combine(Path.GetTempPath(), "PtWorkerTests", Guid.NewGuid().ToString());

            var settings = Options.Create(new WorkerSettings
            {
                OutputFolder = outputFolder,
                IntervalMinutes = 1
            });

            var exporter = new CsvExportService(settings);

            var positions = new[]
            {
                new AggregatedPosition
                {
                    Period = 1,
                    LocalTime = "23:00",
                    Volume = 100
                }
            };

            try
            {
                // Act
                var filePath = await exporter.ExportAsync(positions);
                var fileName = Path.GetFileName(filePath);

                // Assert
                Assert.Matches(@"^PowerPosition_\d{8}_\d{4}\.csv$", fileName);
            }
            finally
            {
                // Cleanup
                if (Directory.Exists(outputFolder))
                {
                    Directory.Delete(outputFolder, recursive: true);
                }
            }
        }


    }
}
