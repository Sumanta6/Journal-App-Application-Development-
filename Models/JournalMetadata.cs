namespace Journalix.Models;

public static class JournalMetadata
{
    public static readonly List<string> Moods = new()
    {
        "😊 Happy", "🎉 Excited", "😌 Relaxed", "🙏 Grateful", "💪 Confident",
        "😐 Calm", "🤔 Thoughtful", "🧐 Curious", "💭 Nostalgic", "😶 Bored",
        "😢 Sad", "😠 Angry", "😰 Stressed", "😔 Lonely", "😟 Anxious"
    };

    public static readonly List<string> PredefinedTags = new()
    {
        "Work", "Career", "Studies", "Family", "Friends", "Relationships",
        "Health", "Fitness", "Personal Growth", "Self-care", "Hobbies",
        "Travel", "Nature", "Finance", "Spirituality",
        "Birthday", "Holiday", "Vacation", "Celebration",
        "Exercise", "Reading", "Writing", "Cooking", "Meditation", "Yoga",
        "Music", "Shopping", "Parenting", "Projects", "Planning", "Reflection"
    };

    public static readonly List<string> Categories = new()
    {
        "Personal", "Work", "Health", "Relationships",
        "Goals", "Gratitude", "Dreams", "Ideas",
        "Travel", "Reflection", "Finance", "Spirituality"
    };
}
