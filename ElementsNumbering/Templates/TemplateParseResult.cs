using System.Collections.Generic;
using System.Linq;

namespace ElementsNumbering.Templates
{
    public class TemplateParseResult
    {
        public bool IsValid { get; set; }
        public List<TemplateToken> Tokens { get; set; } = new List<TemplateToken>();
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();

        /// <summary>
        /// Есть ли подстановка номера. Если нет — все элементы получат одинаковый номер.
        /// </summary>
        public bool HasNumberToken => Tokens.OfType<NumberToken>().Any();

        /// <summary>
        /// Есть ли подстановка уровня. Если нет — номера могут повторяться на разных уровнях.
        /// </summary>
        public bool HasLevelToken => Tokens.OfType<LevelToken>().Any();
    }
}