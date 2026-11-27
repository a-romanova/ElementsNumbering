namespace ElementsNumbering.Templates
{
    public class NumberToken : TemplateToken
    {
        /// <summary>
        /// Количество нулей (разрядность). 0 = без дополнения нулями.
        /// </summary>
        public int Padding { get; }

        public NumberToken(int padding) => Padding = padding;

        public override string Format(ElementData data, int number)
        {
            if (Padding <= 0)
                return number.ToString();

            // Если номер длиннее разрядности — пишем как есть (не обрезаем)
            string numStr = number.ToString();
            return numStr.Length >= Padding
                ? numStr
                : numStr.PadLeft(Padding, '0');
        }
    }
}