
#nullable enable

namespace Inception
{
    /// <summary>
    /// Marks exact spans of the source text. Instructions or criteria are required.
    /// </summary>
    public sealed partial class ExtractQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"extract"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "extract";

        /// <summary>
        /// What to mark, or framing shared by every field in criteria.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Field names mapped to descriptions. A token belongs to at most one field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::System.Collections.Generic.Dictionary<string, string>? Criteria { get; set; }

        /// <summary>
        /// String field of an object state to read. Required when state is an object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// Drops spans with a lower confidence. The API default is 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        /// Widens spans to whole words. The API default is true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snap_to_words")]
        public bool? SnapToWords { get; set; }

        /// <summary>
        /// Adds per-token tags and probabilities to the answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("debug")]
        public bool? Debug { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractQuestion" /> class.
        /// </summary>
        /// <param name="instructions">
        /// What to mark, or framing shared by every field in criteria.
        /// </param>
        /// <param name="criteria">
        /// Field names mapped to descriptions. A token belongs to at most one field.
        /// </param>
        /// <param name="source">
        /// String field of an object state to read. Required when state is an object.
        /// </param>
        /// <param name="threshold">
        /// Drops spans with a lower confidence. The API default is 0.
        /// </param>
        /// <param name="snapToWords">
        /// Widens spans to whole words. The API default is true.
        /// </param>
        /// <param name="debug">
        /// Adds per-token tags and probabilities to the answer.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExtractQuestion(
            string? instructions,
            global::System.Collections.Generic.Dictionary<string, string>? criteria,
            string? source,
            double? threshold,
            bool? snapToWords,
            bool? debug,
            string type = "extract")
        {
            this.Type = type;
            this.Instructions = instructions;
            this.Criteria = criteria;
            this.Source = source;
            this.Threshold = threshold;
            this.SnapToWords = snapToWords;
            this.Debug = debug;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractQuestion" /> class.
        /// </summary>
        public ExtractQuestion()
        {
        }

    }
}