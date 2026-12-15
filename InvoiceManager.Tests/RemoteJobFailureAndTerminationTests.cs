using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using InvoiceManager.Jobs.JobTracker;

namespace InvoiceManager.Tests
{
    public class RemoteJobFailureAndTerminationTests
    {
        [Fact]
        public void RemoteJobTracker_FailJob_SetsStatusToFailedAndIsFinishedTrue()
        {
            var tracker = new RemoteJobTracker();
            var jobId = "test-job-fail-1";
            tracker.CreateJob(jobId, out _);

            var errMsg = "Đăng nhập thất bại: Tên đăng nhập hoặc mật khẩu không đúng";
            tracker.FailJob(jobId, errMsg);

            var info = tracker.GetProgress(jobId);
            Assert.NotNull(info);
            Assert.Equal("Failed", info.Status);
            Assert.True(info.IsFinished);
            Assert.Equal(errMsg, info.ErrorMessage);
            Assert.Equal(errMsg, info.CurrentStage);
            Assert.NotNull(info.FinishedAt);
        }

        [Fact]
        public void RemoteJobTracker_UpdateProgressAfterFailJob_DoesNotOverwriteStatusToRunning()
        {
            var tracker = new RemoteJobTracker();
            var jobId = "test-job-fail-overwrite";
            tracker.CreateJob(jobId, out _);

            tracker.UpdateProgress(jobId, 15, "Đang kết nối...");
            Assert.Equal("Running", tracker.GetProgress(jobId)?.Status);

            // Giả lập xảy ra lỗi
            var errMsg = "Đăng nhập thất bại: Sai mật khẩu";
            tracker.FailJob(jobId, errMsg);

            // Bất kỳ lệnh UpdateProgress nào sau đó cũng KHÔNG ĐƯỢC ghi đè trạng thái Failed thành Running
            tracker.UpdateProgress(jobId, 100, errMsg);

            var info = tracker.GetProgress(jobId);
            Assert.NotNull(info);
            Assert.Equal("Failed", info.Status);
            Assert.True(info.IsFinished);
            Assert.Equal(errMsg, info.ErrorMessage);
        }

        [Fact]
        public void RemoteJobTracker_UpdateProgressAfterCompleteJob_DoesNotOverwriteStatusToRunning()
        {
            var tracker = new RemoteJobTracker();
            var jobId = "test-job-complete-overwrite";
            tracker.CreateJob(jobId, out _);

            tracker.CompleteJob(jobId, "Đã hoàn thành 50 HĐ");
            Assert.Equal("Completed", tracker.GetProgress(jobId)?.Status);
            Assert.True(tracker.GetProgress(jobId)?.IsFinished);

            // UpdateProgress sau CompleteJob không làm thay đổi trạng thái Completed
            tracker.UpdateProgress(jobId, 100, "Một cập nhật muộn");

            var info = tracker.GetProgress(jobId);
            Assert.NotNull(info);
            Assert.Equal("Completed", info.Status);
            Assert.True(info.IsFinished);
        }

        [Fact]
        public void RemoteJobTracker_UpdateProgressAfterCancelJob_DoesNotOverwriteStatusToRunning()
        {
            var tracker = new RemoteJobTracker();
            var jobId = "test-job-cancel-overwrite";
            tracker.CreateJob(jobId, out _);

            tracker.CancelJob(jobId);
            Assert.Equal("Cancelled", tracker.GetProgress(jobId)?.Status);
            Assert.True(tracker.GetProgress(jobId)?.IsFinished);

            tracker.UpdateProgress(jobId, 50, "Cố cập nhật...");

            var info = tracker.GetProgress(jobId);
            Assert.NotNull(info);
            Assert.Equal("Cancelled", info.Status);
            Assert.True(info.IsFinished);
        }

        [Fact]
        public void RemoteJobTracker_AddErrorAndLogs_PersistsCorrectly()
        {
            var tracker = new RemoteJobTracker();
            var jobId = "test-job-logs";
            tracker.CreateJob(jobId, out _);

            tracker.AddLog(jobId, "Log line 1");
            tracker.AddError(jobId, "Error message 1");

            var info = tracker.GetProgress(jobId);
            Assert.NotNull(info);
            Assert.Single(info.Errors);
            Assert.Contains("Error message 1", info.Errors[0]);
            Assert.True(info.Logs.Count >= 1);
        }
    }
}

