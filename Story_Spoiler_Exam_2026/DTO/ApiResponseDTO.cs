using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Story_Spoiler_Exam_2026.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("storyId")]
        public string? StoryId { get; set; }
    }
}
