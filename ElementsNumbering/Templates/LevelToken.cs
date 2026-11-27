namespace ElementsNumbering.Templates
{
    public class LevelToken : TemplateToken
    {
        public string NoLevelText { get; }

        public LevelToken(string noLevelText) => NoLevelText = noLevelText;

        public override string Format(ElementData data, int number)
        {
            return data.HasLevel ? data.LevelName : NoLevelText;
        }
    }
}