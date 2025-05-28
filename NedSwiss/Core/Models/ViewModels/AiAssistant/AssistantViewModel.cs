using System.ComponentModel.DataAnnotations;

namespace NedSwiss.Core.Models.ViewModels.AiAssistant
{
    public class AssistantViewModel
    {
        [Display(Name = "💬 أدخل سؤالك:")] // Your label text
        public string Question { get; set; }

        [Display(Name = "🧠 الرد من الذكاء الصناعي:")] // Your label text
        public string? Answer { get; set; }

        public bool HasAnswer => !string.IsNullOrEmpty(Answer);
    }
}
