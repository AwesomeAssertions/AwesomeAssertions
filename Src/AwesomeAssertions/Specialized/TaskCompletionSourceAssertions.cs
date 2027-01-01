using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AwesomeAssertions.Common;
using AwesomeAssertions.Execution;

namespace AwesomeAssertions.Specialized;

#pragma warning disable CS0659, S1206 // Ignore not overriding Object.GetHashCode()
#pragma warning disable CA1065 // Ignore throwing NotSupportedException from Equals

#if NET
/// <summary>
/// Contains a number of methods to assert that a <see cref="TaskCompletionSource"/> yields the expected result.
/// </summary>
public class TaskCompletionSourceAssertions : TaskCompletionSourceAssertionsBase
{
    private readonly TaskCompletionSource subject;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskCompletionSourceAssertions"/> class.
    /// </summary>
    /// <param name="tcs">The <see cref="TaskCompletionSource"/> to assert on.</param>
    /// <param name="assertionChain">
    /// The <see cref="AssertionChain"/> that manages the state of the assertion and is used to report failures.
    /// </param>
    public TaskCompletionSourceAssertions(TaskCompletionSource tcs, AssertionChain assertionChain)
        : this(tcs, assertionChain, new Clock())
    {
        CurrentAssertionChain = assertionChain;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskCompletionSourceAssertions"/> class.
    /// </summary>
    /// <param name="tcs">The <see cref="TaskCompletionSource"/> to assert on.</param>
    /// <param name="assertionChain">
    /// The <see cref="AssertionChain"/> that manages the state of the assertion and is used to report failures.
    /// </param>
    /// <param name="clock">The clock used to measure elapsed time.</param>
    public TaskCompletionSourceAssertions(TaskCompletionSource tcs, AssertionChain assertionChain, IClock clock)
        : base(clock)
    {
        subject = tcs;
        CurrentAssertionChain = assertionChain;
    }

    /// <summary>
    /// Provides access to the <see cref="AssertionChain"/> that this assertion class was initialized with.
    /// </summary>
    public AssertionChain CurrentAssertionChain { get; }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource"/> will complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The allowed time span for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    public async Task<AndConstraint<TaskCompletionSourceAssertions>> CompleteWithin(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .ForCondition(subject is not null)
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected {context} to complete within {0}{reason}, but found <null>.", timeSpan);

        if (CurrentAssertionChain.Succeeded)
        {
            bool completesWithinTimeout = await CompletesWithinTimeoutAsync(subject!.Task, timeSpan);
            CurrentAssertionChain
                .ForCondition(completesWithinTimeout)
                .BecauseOf(because, becauseArgs)
                .FailWith("Expected {context:task} to complete within {0}{reason}.", timeSpan);
        }

        return new AndConstraint<TaskCompletionSourceAssertions>(this);
    }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource"/> will complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The allowed time span for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    /// <remarks>
    /// This method is obsolete and will be removed in a future version. Use <see cref="CompleteWithin"/> instead.
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Task<AndConstraint<TaskCompletionSourceAssertions>> CompleteWithinAsync(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        => CompleteWithin(timeSpan, because, becauseArgs);

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource"/> will not complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The time span to wait for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    public async Task<AndConstraint<TaskCompletionSourceAssertions>> NotCompleteWithin(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .ForCondition(subject is not null)
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected {context} to not complete within {0}{reason}, but found <null>.", timeSpan);

        if (CurrentAssertionChain.Succeeded)
        {
            bool completesWithinTimeout = await CompletesWithinTimeoutAsync(subject!.Task, timeSpan);
            CurrentAssertionChain
                .ForCondition(!completesWithinTimeout)
                .BecauseOf(because, becauseArgs)
                .FailWith("Expected {context:task} to not complete within {0}{reason}.", timeSpan);
        }

        return new AndConstraint<TaskCompletionSourceAssertions>(this);
    }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource"/> will not complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The time span to wait for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    /// <remarks>
    /// This method is obsolete and will be removed in a future version. Use <see cref="NotCompleteWithin"/> instead.
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Task<AndConstraint<TaskCompletionSourceAssertions>> NotCompleteWithinAsync(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        => NotCompleteWithin(timeSpan, because, becauseArgs);
}
#endif

/// <summary>
/// Contains a number of methods to assert that a <see cref="TaskCompletionSource{T}"/> yields the expected result.
/// </summary>
public class TaskCompletionSourceAssertions<T> : TaskCompletionSourceAssertionsBase
{
    private readonly TaskCompletionSource<T> subject;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskCompletionSourceAssertions{T}"/> class.
    /// </summary>
    /// <param name="tcs">The <see cref="TaskCompletionSource{T}"/> to assert on.</param>
    /// <param name="assertionChain">
    /// The <see cref="AssertionChain"/> that manages the state of the assertion and is used to report failures.
    /// </param>
    public TaskCompletionSourceAssertions(TaskCompletionSource<T> tcs, AssertionChain assertionChain)
        : this(tcs, assertionChain, new Clock())
    {
        CurrentAssertionChain = assertionChain;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskCompletionSourceAssertions{T}"/> class.
    /// </summary>
    /// <param name="tcs">The <see cref="TaskCompletionSource{T}"/> to assert on.</param>
    /// <param name="assertionChain">
    /// The <see cref="AssertionChain"/> that manages the state of the assertion and is used to report failures.
    /// </param>
    /// <param name="clock">The clock used to measure elapsed time.</param>
    public TaskCompletionSourceAssertions(TaskCompletionSource<T> tcs, AssertionChain assertionChain, IClock clock)
        : base(clock)
    {
        subject = tcs;
        CurrentAssertionChain = assertionChain;
    }

    /// <summary>
    /// Provides access to the <see cref="AssertionChain"/> that this assertion class was initialized with.
    /// </summary>
    public AssertionChain CurrentAssertionChain { get; }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource{T}"/> will complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The allowed time span for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    public async Task<AndWhichConstraint<TaskCompletionSourceAssertions<T>, T>> CompleteWithin(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .ForCondition(subject is not null)
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected {context} to complete within {0}{reason}, but found <null>.", timeSpan);

        if (CurrentAssertionChain.Succeeded)
        {
            bool completesWithinTimeout = await CompletesWithinTimeoutAsync(subject!.Task, timeSpan);

            CurrentAssertionChain
                .ForCondition(completesWithinTimeout)
                .BecauseOf(because, becauseArgs)
                .FailWith("Expected {context:task} to complete within {0}{reason}.", timeSpan);

#pragma warning disable CA1849 // Call async methods when in an async method
            T result = subject.Task.IsCompleted ? subject.Task.Result : default;
#pragma warning restore CA1849 // Call async methods when in an async method
            return new AndWhichConstraint<TaskCompletionSourceAssertions<T>, T>(this, result, CurrentAssertionChain, ".Result");
        }

        return new AndWhichConstraint<TaskCompletionSourceAssertions<T>, T>(this, default(T));
    }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource{T}"/> will complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The allowed time span for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    /// <remarks>
    /// This method is obsolete and will be removed in a future version. Use <see cref="CompleteWithin"/> instead.
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Task<AndWhichConstraint<TaskCompletionSourceAssertions<T>, T>> CompleteWithinAsync(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        => CompleteWithin(timeSpan, because, becauseArgs);

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource{T}"/> will not complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The time span to wait for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    public async Task<AndConstraint<TaskCompletionSourceAssertions<T>>> NotCompleteWithin(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        CurrentAssertionChain
            .ForCondition(subject is not null)
            .BecauseOf(because, becauseArgs)
            .FailWith("Did not expect {context} to complete within {0}{reason}, but found <null>.", timeSpan);

        if (CurrentAssertionChain.Succeeded)
        {
            bool completesWithinTimeout = await CompletesWithinTimeoutAsync(subject!.Task, timeSpan);

            CurrentAssertionChain
                .ForCondition(!completesWithinTimeout)
                .BecauseOf(because, becauseArgs)
                .FailWith("Did not expect {context:task} to complete within {0}{reason}.", timeSpan);
        }

        return new AndConstraint<TaskCompletionSourceAssertions<T>>(this);
    }

    /// <summary>
    /// Asserts that the <see cref="Task"/> of the current <see cref="TaskCompletionSource{T}"/> will not complete within the specified time.
    /// </summary>
    /// <param name="timeSpan">The time span to wait for the operation.</param>
    /// <param name="because">
    /// A formatted phrase as is supported by <see cref="string.Format(string,object[])" /> explaining why the assertion
    /// is needed. If the phrase does not start with the word <i>because</i>, it is prepended automatically.
    /// </param>
    /// <param name="becauseArgs">
    /// Zero or more objects to format using the placeholders in <paramref name="because" />.
    /// </param>
    /// <remarks>
    /// This method is obsolete and will be removed in a future version. Use <see cref="NotCompleteWithin"/> instead.
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Task<AndConstraint<TaskCompletionSourceAssertions<T>>> NotCompleteWithinAsync(
        TimeSpan timeSpan, [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        => NotCompleteWithin(timeSpan, because, becauseArgs);
}
