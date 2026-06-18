namespace Polly;
/// <summary>
/// Defines a builder for creating predicates for <typeparamref name = "TResult"/> and <see cref = "Exception"/> combinations.
/// </summary>
/// <typeparam name = "TResult">The type of the result.</typeparam>
public partial class PredicateBuilder<TResult>
{
    private readonly List<Predicate<Outcome<TResult>>> _predicates = [];
    /// <summary>
    /// Adds a predicate for handling exceptions of the specified type.
    /// </summary>
    /// <typeparam name = "TException">The type of the exception to handle.</typeparam>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    public PredicateBuilder<TResult> Handle<TException>()
        where TException : Exception
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Adds a predicate for handling exceptions of the specified type.
    /// </summary>
    /// <typeparam name = "TException">The type of the exception to handle.</typeparam>
    /// <param name = "predicate">The predicate function to use for handling the exception.</param>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    /// <exception cref = "ArgumentNullException">Thrown when the <paramref name = "predicate"/> is <see langword="null"/>.</exception>
    public PredicateBuilder<TResult> Handle<TException>(Func<TException, bool> predicate)
        where TException : Exception
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Adds a predicate for handling inner exceptions of the specified type.
    /// </summary>
    /// <typeparam name = "TException">The type of the inner exception to handle.</typeparam>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    /// <remarks>
    /// This method will also handle any exception found for <see cref = "Exception.InnerException"/> of
    /// an <see cref = "Exception"/>, or at any level of nesting within an <see cref = "AggregateException"/>.
    /// </remarks>
    public PredicateBuilder<TResult> HandleInner<TException>()
        where TException : Exception
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Adds a predicate for handling inner exceptions of the specified type.
    /// </summary>
    /// <typeparam name = "TException">The type of the inner exception to handle.</typeparam>
    /// <param name = "predicate">The predicate function to use for handling the inner exception.</param>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    /// <exception cref = "ArgumentNullException">Thrown when the <paramref name = "predicate"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// This method will also handle any exception found for <see cref = "Exception.InnerException"/> of
    /// an <see cref = "Exception"/>, or at any level of nesting within an <see cref = "AggregateException"/>.
    /// </remarks>
    public PredicateBuilder<TResult> HandleInner<TException>(Func<TException, bool> predicate)
        where TException : Exception
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Adds a predicate for handling results.
    /// </summary>
    /// <param name = "predicate">The predicate function to use for handling the result.</param>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    public PredicateBuilder<TResult> HandleResult(Func<TResult, bool> predicate)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Adds a predicate for handling results with a specific value.
    /// </summary>
    /// <param name = "result">The result value to handle.</param>
    /// <param name = "comparer">The comparer to use for comparing results. If <see langword="null"/> , the default comparer is used.</param>
    /// <returns>The same instance of the <see cref = "PredicateBuilder{TResult}"/> for chaining.</returns>
    public PredicateBuilder<TResult> HandleResult(TResult result, IEqualityComparer<TResult>? comparer = null)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Builds the predicate.
    /// </summary>
    /// <returns>An instance of predicate delegate.</returns>
    /// <exception cref = "InvalidOperationException">Thrown when no predicates were configured using this builder.</exception>
    /// <remarks>
    /// The returned predicate will return <see langword="true"/> if any of the configured predicates return <see langword="true"/>.
    /// Please be aware of the performance penalty if you register too many predicates with this builder. In such case, it's better to create your own predicate
    /// manually as a delegate.
    /// </remarks>
    public Predicate<Outcome<TResult>> Build()
    {
        throw new System.NotImplementedException();
    }

    internal Func<TArgs, ValueTask<bool>> Build<TArgs>()
        where TArgs : IOutcomeArguments<TResult>
    {
        throw new System.NotImplementedException();
    }

    private static Predicate<Outcome<TResult>> CreatePredicate(Predicate<Outcome<TResult>>[] predicates)
    {
        throw new System.NotImplementedException();
    }

    private PredicateBuilder<TResult> Add(Predicate<Outcome<TResult>> predicate)
    {
        throw new System.NotImplementedException();
    }
}