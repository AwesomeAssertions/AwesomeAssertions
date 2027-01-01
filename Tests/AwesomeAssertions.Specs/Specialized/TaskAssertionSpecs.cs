using System;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions.Execution;
using AwesomeAssertions.Extensions;
using Xunit;
using Xunit.Sdk;
using static AwesomeAssertions.FluentActions;

namespace AwesomeAssertions.Specs.Specialized;

// xUnit1051: xUnit V3 wants to ensure using overloads with CancellationToken.
// But .NET Framework does not support CancellationToken for these methods.
// Therefore, we ignore this warning.
#pragma warning disable xUnit1051

public static class TaskAssertionSpecs
{
    public class Extension
    {
        [Fact]
        public void When_getting_the_subject_it_should_remain_unchanged()
        {
            // Arrange
            Func<Task<int>> subject = () => Task.FromResult(42);

            // Act
            Action action = () => subject.Should().Subject.As<object>().Should().BeSameAs(subject);

            // Assert
            action.Should().NotThrow("the Subject should remain the same");
        }
    }

    public class NotThrow
    {
        [Fact]
        public void Chaining_after_one_assertion()
        {
            // Arrange
            Func<Task<int>> subject = () => Task.FromResult(42);

            // Act
            Action action = () => subject.Should().Subject.As<object>().Should().BeSameAs(subject);

            // Assert
            action.Should().NotThrow("the Subject should remain the same").And.NotBeNull();
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.CompletedTask;

            // Act
            Func<Task> action = () => subject.Should().NotThrowAsync();

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_using_obsolete_version_for_a_specific_exception_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.CompletedTask;

            // Act
            Func<Task> action = () => subject.Should().NotThrowAsync<InvalidOperationException>();

            // Assert
            await action.Should().NotThrow();
        }
    }

    public class NotThrowAfter
    {
        [Fact]
        public void Chaining_after_one_assertion()
        {
            // Arrange
            Func<Task<int>> subject = () => Task.FromResult(42);

            // Act
            Action action = () => subject.Should().Subject.As<object>().Should().BeSameAs(subject);

            // Assert
            action.Should().NotThrowAfter(1.Seconds(), 1.Seconds()).And.NotBeNull();
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.CompletedTask;
            var clock = new FakeClock();

            // Act
            Func<Task> action = () => subject.Should(clock).NotThrowAfterAsync(1.Seconds(), 10.Milliseconds());

            // Assert
            await action.Should().NotThrow();
        }
    }

    public class CompleteWithin
    {
        [Fact]
        public async Task When_subject_is_null_it_should_throw()
        {
            // Arrange
            var timeSpan = 0.Milliseconds();
            Func<Task> action = null;

            // Act
            Func<Task> testAction = () =>
                action.Should().CompleteWithin(timeSpan, "we want to test the {0} message", "failure");

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Fact]
        public async Task When_task_completes_fast_it_should_succeed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
                taskFactory.Awaiting(t => (Task)t.Task).Should(timer).CompleteWithin(100.Milliseconds());

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_task_consumes_time_in_sync_portion_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t =>
                {
                    // simulate sync work longer than accepted time
                    timer.Delay(101.Milliseconds());
                    return (Task)t.Task;
                })
                .Should(timer)
                .CompleteWithin(100.Milliseconds());

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task When_task_completes_late_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
                taskFactory.Awaiting(t => (Task)t.Task).Should(timer).CompleteWithin(100.Milliseconds());

            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task Canceled_tasks_are_also_completed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task)
                .Should(timer)
                .CompleteWithin(100.Milliseconds());

            taskFactory.SetCanceled();
            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task Excepted_tasks_unexpectedly_completed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task)
                .Should(timer)
                .CompleteWithin(100.Milliseconds());

            taskFactory.SetException(new OperationCanceledException());
            timer.Complete();

            // Assert
            await action.Should().Throw<OperationCanceledException>();
        }
    }

    public class NotCompleteWithin
    {
        [Fact]
        public async Task When_subject_is_null_it_should_throw()
        {
            // Arrange
            var timeSpan = 0.Milliseconds();
            Func<Task> action = null;

            // Act
            Func<Task> testAction = () =>
                action.Should().NotCompleteWithin(timeSpan, "we want to test the {0} message", "failure");

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Fact]
        public async Task When_task_completes_fast_it_should_throw()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task).Should(timer)
                .NotCompleteWithin(100.Milliseconds());

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task When_task_consumes_time_in_sync_portion_it_should_succeed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t =>
                {
                    // simulate sync work longer than accepted time
                    timer.Delay(101.Milliseconds());
                    return (Task)t.Task;
                })
                .Should(timer)
                .NotCompleteWithin(100.Milliseconds());

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_task_completes_late_it_should_succeed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task).Should(timer)
                .NotCompleteWithin(100.Milliseconds());

            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task Canceled_tasks_are_also_completed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task).Should(timer)
                .NotCompleteWithin(100.Milliseconds());

            taskFactory.SetCanceled();
            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task Excepted_tasks_unexpectedly_completed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task).Should(timer)
                .NotCompleteWithin(100.Milliseconds());

            taskFactory.SetException(new OperationCanceledException());
            timer.Complete();

            // Assert
            await action.Should().Throw<OperationCanceledException>();
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () => taskFactory
                .Awaiting(t => (Task)t.Task).Should(timer)
                .NotCompleteWithinAsync(100.Milliseconds());

            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }
    }

    public class Throw
    {
        [Fact]
        public async Task When_subject_is_null_it_should_throw()
        {
            // Arrange
            Func<Task> action = null;

            // Act
            Func<Task> testAction = () =>
                action.Should().Throw<InvalidOperationException>("we want to test the {0} message", "failure");

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Fact]
        public async Task When_subject_is_null_in_assertion_scope_it_should_throw()
        {
            // Arrange
            Func<Task> action = null;

            // Act
            Func<Task> testAction = async () =>
            {
                using var _ = new AssertionScope();

                await action.Should().Throw<InvalidOperationException>("we want to test the {0} message", "failure");
            };

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Fact]
        public async Task When_task_throws_it_should_succeed()
        {
            // Act
            Func<Task> action = () =>
            {
                return
                    Awaiting(() => Task.FromException(new InvalidOperationException("foo")))
                        .Should().Throw<InvalidOperationException>();
            };

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_task_throws_unexpected_exception_it_should_fail()
        {
            // Act
            Func<Task> action = () =>
            {
                return
                    Awaiting(() => Task.FromException(new NotSupportedException("foo")))
                        .Should().Throw<InvalidOperationException>();
            };

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown,"
                + " but found <System.NotSupportedException>:*foo*");
        }

        [Fact]
        public async Task When_task_completes_without_exception_it_should_fail()
        {
            // Act
            Func<Task> action = () =>
            {
                return
                    Awaiting(() => Task.CompletedTask)
                        .Should().Throw<InvalidOperationException>();
            };

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown, but no exception was thrown.");
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.FromException(new InvalidOperationException());

            // Act
            Func<Task> action = async () => await subject.Should().ThrowAsync<InvalidOperationException>();

            // Assert
            await action.Should().NotThrow();
        }
    }

    public class ThrowWithin
    {
        [Fact]
        public async Task When_subject_is_null_it_should_throw()
        {
            // Arrange
            Func<Task> action = null;

            // Act
            Func<Task> testAction = () => action.Should().ThrowWithin<InvalidOperationException>(
                100.Milliseconds(), "we want to test the {0} message", "failure");

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Fact]
        public async Task When_subject_is_null_in_assertion_scope_it_should_throw()
        {
            // Arrange
            Func<Task> action = null;

            // Act
            Func<Task> testAction = async () =>
            {
                using var _ = new AssertionScope();

                await action.Should().ThrowWithin<InvalidOperationException>(
                    100.Milliseconds(), "we want to test the {0} message", "failure");
            };

            // Assert
            await testAction.Should().Throw<XunitException>()
                .WithMessage("*because we want to test the failure message*found <null>*");
        }

        [Theory]
        [InlineData(99)]
        [InlineData(100)]
        public async Task When_task_throws_fast_it_should_succeed(int delay)
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return taskFactory
                    .Awaiting(t => (Task)t.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(100.Ticks());
            };

            timer.Delay(delay.Ticks());
            taskFactory.SetException(new InvalidOperationException("foo"));

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_task_throws_slow_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return taskFactory
                    .Awaiting(t => (Task)t.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(100.Ticks());
            };

            timer.Delay(101.Ticks());
            taskFactory.SetException(new InvalidOperationException("foo"));
            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task When_task_throws_asynchronous_it_should_succeed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return Awaiting(() => (Task)taskFactory.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(1.Seconds());
            };

            _ = action.Invoke();
            taskFactory.SetException(new InvalidOperationException("foo"));

            // Assert
            await action.Should().NotThrow();
        }

        [Fact]
        public async Task When_task_not_completes_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return taskFactory
                    .Awaiting(t => (Task)t.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(
                        100.Ticks(), "we want to test the {0} message", "failure");
            };

            timer.Delay(101.Ticks());

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown within 10.0µs"
                + " because we want to test the failure message,"
                + " but no exception was thrown.");
        }

        [Fact]
        public async Task When_task_completes_without_exception_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return taskFactory
                    .Awaiting(t => (Task)t.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(100.Milliseconds());
            };

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown within 100ms, but no exception was thrown.");
        }

        [Fact]
        public async Task When_task_throws_unexpected_exception_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return taskFactory
                    .Awaiting(t => (Task)t.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(100.Milliseconds());
            };

            taskFactory.SetException(new NotSupportedException("foo"));

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown within 100ms,"
                + " but found <System.NotSupportedException>:*foo*");
        }

        [Fact]
        public async Task When_task_throws_unexpected_exception_asynchronous_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return Awaiting(() => (Task)taskFactory.Task)
                    .Should(timer).ThrowWithin<InvalidOperationException>(1.Seconds());
            };

            _ = action.Invoke();
            taskFactory.SetException(new NotSupportedException("foo"));

            // Assert
            await action.Should().Throw<XunitException>().WithMessage(
                "Expected a <System.InvalidOperationException> to be thrown within 1s,"
                + " but found <System.NotSupportedException>:*foo*");
        }

        [Fact]
        public async Task When_task_is_canceled_before_timeout_it_succeeds()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return Awaiting(() => (Task)taskFactory.Task)
                    .Should(timer).ThrowWithin<TaskCanceledException>(1.Seconds());
            };

            _ = action.Invoke();

            taskFactory.SetCanceled();
            timer.Complete();

            // Assert
            await action.Should().NotThrow<XunitException>();
        }

        [Fact]
        public async Task When_task_is_canceled_after_timeout_it_fails()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
            {
                return Awaiting(() => (Task)taskFactory.Task)
                    .Should(timer).ThrowWithin<TaskCanceledException>(1.Seconds());
            };

            _ = action.Invoke();

            timer.Delay(1.Seconds());
            taskFactory.SetCanceled();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.FromException(new InvalidOperationException());

            // Act
            Func<Task> action = async () =>
                await subject.Should().ThrowWithinAsync<InvalidOperationException>(1.Seconds());

            // Assert
            await action.Should().NotThrow();
        }
    }

    public class ThrowExactly
    {
        [Fact]
        public async Task Does_not_continue_assertion_on_exact_exception_type()
        {
            // Arrange
            var a = () => Task.Delay(1);

            // Act
            using var scope = new AssertionScope();
            await a.Should().ThrowExactly<InvalidOperationException>();

            // Assert
            scope.Discard().Should().ContainSingle()
                .Which.Should().Match("*InvalidOperationException*no exception*");
        }

        [Fact]
        public async Task When_using_obsolete_version_it_succeeds()
        {
            // Arrange
            Func<Task> subject = () => Task.FromException(new InvalidOperationException());

            // Act
            Func<Task> action = async () => await subject.Should().ThrowExactlyAsync<InvalidOperationException>();

            // Assert
            await action.Should().NotThrow();
        }
    }

    [Collection("UIFacts")]
    public class CompleteWithinUIFacts
    {
        [UIFact]
        public async Task When_task_completes_fast_it_should_succeed()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
                taskFactory.Awaiting(t => (Task)t.Task).Should(timer).CompleteWithin(100.Milliseconds());

            taskFactory.SetResult(true);
            timer.Complete();

            // Assert
            await action.Should().NotThrow();
        }

        [UIFact]
        public async Task When_task_completes_late_it_should_fail()
        {
            // Arrange
            var timer = new FakeClock();
            var taskFactory = new TaskCompletionSource<bool>();

            // Act
            Func<Task> action = () =>
                taskFactory.Awaiting(t => (Task)t.Task).Should(timer).CompleteWithin(100.Milliseconds());

            timer.Complete();

            // Assert
            await action.Should().Throw<XunitException>();
        }

        [UIFact]
        public async Task When_task_is_checking_synchronization_context_it_should_succeed()
        {
            // Arrange
            Func<Task> task = CheckContextAsync;

            // Act
            Func<Task> action = () => this.Awaiting(_ => task()).Should().CompleteWithin(1.Seconds());

            // Assert
            await action.Should().NotThrow();

            async Task CheckContextAsync()
            {
                await Task.Delay(1);
                SynchronizationContext.Current.Should().NotBeNull();
            }
        }
    }
}
