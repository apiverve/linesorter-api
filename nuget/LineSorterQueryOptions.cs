using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.LineSorter
{
    /// <summary>
    /// Query options for the Line Sorter API
    /// </summary>
    public class LineSorterQueryOptions
    {
        /// <summary>
        /// Array of text lines to sort (max 10,000)
        /// </summary>
        [JsonProperty("lines")]
        public List<string> Lines { get; set; }

        /// <summary>
        /// Sort order
        /// </summary>
        [JsonProperty("order")]
        public string Order { get; set; }

        /// <summary>
        /// Enable case-sensitive sorting
        /// </summary>
        [JsonProperty("caseSensitive")]
        public bool? CaseSensitive { get; set; }

        /// <summary>
        /// Natural (numeric-aware) order: runs of digits compare as numbers, so item2 sorts before item10
        /// </summary>
        [JsonProperty("natural")]
        public bool? Natural { get; set; }

        /// <summary>
        /// Remove duplicate lines before sorting (case-insensitive unless caseSensitive is true); the first spelling is kept
        /// </summary>
        [JsonProperty("unique")]
        public bool? Unique { get; set; }
    }
}
