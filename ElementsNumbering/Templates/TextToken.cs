namespace ElementsNumbering.Templates
{
    public class TextToken : TemplateToken
    {
        public string Text { get; }

        public TextToken(string text) => Text = text;

        public override string Format(ElementData data, int number) => Text;
    }
}