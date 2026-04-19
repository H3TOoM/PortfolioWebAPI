namespace PortfolioWebAPI.Extensions
{
    public static class NullCheckExtensions
    {
        /// <summary>
        /// Executes a mapping function if the object is not null, otherwise returns null.
        /// Useful for clean null checking with DTO mapping.
        /// </summary>
        public static TResult? IfNotNull<T, TResult>(this T? obj, Func<T, TResult> mapper) 
            where T : class
            where TResult : class
        {
            return obj == null ? null : mapper(obj);
        }

        /// <summary>
        /// Checks if an object is not null and executes an async mapping function.
        /// </summary>
        public static async Task<TResult?> IfNotNullAsync<T, TResult>(this T? obj, Func<T, Task<TResult>> mapper) 
            where T : class
            where TResult : class
        {
            return obj == null ? null : await mapper(obj);
        }
    }
}
