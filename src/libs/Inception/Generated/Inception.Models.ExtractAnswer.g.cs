
#nullable enable

namespace Inception
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ExtractAnswer
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"extract"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "extract";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spans")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Inception.ExtractSpan>> Spans { get; set; }

        /// <summary>
        /// Probability, per field, that the text contains nothing for it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_stated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double> NotStated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokens")]
        public global::System.Collections.Generic.IList<global::Inception.ExtractToken>? Tokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractAnswer" /> class.
        /// </summary>
        /// <param name="spans"></param>
        /// <param name="notStated">
        /// Probability, per field, that the text contains nothing for it.
        /// </param>
        /// <param name="tokens"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExtractAnswer(
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<global::Inception.ExtractSpan>> spans,
            global::System.Collections.Generic.Dictionary<string, double> notStated,
            global::System.Collections.Generic.IList<global::Inception.ExtractToken>? tokens,
            string type = "extract")
        {
            this.Type = type;
            this.Spans = spans ?? throw new global::System.ArgumentNullException(nameof(spans));
            this.NotStated = notStated ?? throw new global::System.ArgumentNullException(nameof(notStated));
            this.Tokens = tokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractAnswer" /> class.
        /// </summary>
        public ExtractAnswer()
        {
        }

    }
}