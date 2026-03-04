namespace PointsBet_Backend_Online_Code_Test
{
    /// <summary>
    /// String Formatting Helper Class
    /// </summary>
    public static class StringFormatter
    {
        /// <summary>
        /// Converts string array to comma separated list enclosed with quotes from arg
        /// </summary>
        /// <param name="items"></param>
        /// <param name="quote"></param>
        /// <returns></returns>
        public static string ToCommaSeparatedList(this string[] items, string quote)
        {
            // handles null or empty array
            if (items == null || items.Length == 0) return string.Empty;

            // filters null or empty or whitepsace entries
            var processedItems = items.Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => $"{quote}{item}{quote}")
                .ToArray();
            
            return string.Join(", ", processedItems);
        }
    }
}
