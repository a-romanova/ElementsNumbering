using System.Threading.Tasks;

namespace ElementsNumbering.Templates
{
    public abstract class TemplateToken
    {
        public abstract string Format(ElementData data, int number);
    }
}